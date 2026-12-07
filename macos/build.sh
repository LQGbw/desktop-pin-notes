#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
rm -rf dist/mac
rm -f dist/DesktopNotes-Mac-arm64.zip
mkdir -p dist/mac/Sticky.app/Contents/MacOS dist/swift-cache
swiftc -target arm64-apple-macosx13.0 -module-cache-path dist/swift-cache -O -framework AppKit macos/DesktopNotes.swift -o dist/mac/Sticky.app/Contents/MacOS/DesktopNotes
python3 - <<'PY'
import plistlib
from pathlib import Path
p=Path('dist/mac/Sticky.app/Contents/Info.plist')
p.write_bytes(plistlib.dumps({'CFBundleExecutable':'DesktopNotes','CFBundleIdentifier':'io.github.lqgbw.desktop-pin-notes','CFBundleName':'Sticky','CFBundleDisplayName':'Sticky','CFBundlePackageType':'APPL','CFBundleShortVersionString':'0.5.0','CFBundleVersion':'8','LSMinimumSystemVersion':'13.0','NSHighResolutionCapable':True,'NSPrincipalClass':'NSApplication','CFBundleIconFile':'StickyIcon'}))
PY
mkdir -p dist/mac/Sticky.app/Contents/Resources
cp Assets/material-*.png Assets/StickyIcon.png Assets/StickyIcon.icns dist/mac/Sticky.app/Contents/Resources/
codesign --force --deep --sign "${STICKY_SIGN_IDENTITY:--}" dist/mac/Sticky.app
codesign --verify --deep --strict dist/mac/Sticky.app
cp macos/使用说明.txt dist/mac/Readme-Mac.txt
cp README.md CHANGELOG.md dist/mac/
ditto -c -k --sequesterRsrc dist/mac dist/DesktopNotes-Mac-arm64.zip
shasum -a 256 dist/DesktopNotes-Mac-arm64.zip > dist/SHA256SUMS-Mac.txt
