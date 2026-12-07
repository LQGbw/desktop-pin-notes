#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
edge_tmp=$(mktemp -d /tmp/sticky-edge.XXXXXX)
trap 'rm -rf "$edge_tmp"' EXIT
python3 - "$edge_tmp" <<'PY'
from pathlib import Path
import sys
source=Path('macos/DesktopNotes.swift').read_text().split('let app = NSApplication.shared\nlet delegate = NotesApp()')[0]
# In-memory tests must never write real user notes.
source=source.replace('pending = task; DispatchQueue.main.asyncAfter(deadline: .now() + 0.6, execute: task)','pending = task')
source=source.replace('_ = owner.save()', '_ = true')
Path(sys.argv[1]+'/Checks.swift').write_text(source+Path('tests/EdgeDockChecks.swift').read_text())
PY
swiftc -module-cache-path /tmp/sticky-module-cache "$edge_tmp/Checks.swift" -o "$edge_tmp/Checks"
"$edge_tmp/Checks"
