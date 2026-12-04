import AppKit

struct Note: Codable {
    var id = UUID().uuidString
    var text = ""
    var x: Double = 160
    var y: Double = 250
    var width: Double = 340
    var height: Double = 320
    var pinned = true
    var locked = false
    var color = 0
    var style: String?
    var opacity: Double?
    var customColor: [Double]?
    var collapsed: Bool?
    var ballX: Double?
    var ballY: Double?
}

final class NotesApp: NSObject, NSApplicationDelegate {
    var notes: [NoteWindow] = []
    var status: NSStatusItem!
    var pending: DispatchWorkItem?
    let folder = FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask)[0].appendingPathComponent("DesktopPinNotes")
    var dataURL: URL { folder.appendingPathComponent("notes.json") }
    var saveFailed = false
    func applicationDidFinishLaunching(_ notification: Notification) {
        let main = NSMenu()
        let appItem = NSMenuItem(); main.addItem(appItem)
        let appMenu = NSMenu(); appItem.submenu = appMenu
        appMenu.addItem(withTitle: "退出Sticky", action: #selector(NSApplication.terminate(_:)), keyEquivalent: "q")
        let file = NSMenuItem(title: "便签", action: nil, keyEquivalent: ""); main.addItem(file)
        let fileMenu = NSMenu(); file.submenu = fileMenu
        fileMenu.addItem(item("新建便签", #selector(newNote), key: "n"))
        fileMenu.addItem(item("显示全部", #selector(showAll)))
        fileMenu.addItem(item("隐藏全部", #selector(hideAll)))
        let edit = NSMenuItem(title: "编辑", action: nil, keyEquivalent: ""); main.addItem(edit)
        let editMenu = NSMenu(); edit.submenu = editMenu
        editMenu.addItem(withTitle: "撤销", action: Selector(("undo:")), keyEquivalent: "z")
        editMenu.addItem(withTitle: "剪切", action: #selector(NSText.cut(_:)), keyEquivalent: "x")
        editMenu.addItem(withTitle: "复制", action: #selector(NSText.copy(_:)), keyEquivalent: "c")
        editMenu.addItem(withTitle: "粘贴", action: #selector(NSText.paste(_:)), keyEquivalent: "v")
        editMenu.addItem(withTitle: "全选", action: #selector(NSText.selectAll(_:)), keyEquivalent: "a")
        NSApp.mainMenu = main
        status = NSStatusBar.system.statusItem(withLength: NSStatusItem.squareLength)
        status.button?.image = NSImage(systemSymbolName: "note.text", accessibilityDescription: "Sticky")
        status.button?.toolTip = "Sticky"
        let menu = NSMenu()
        menu.addItem(item("新建便签", #selector(newNote)))
        menu.addItem(item("显示全部", #selector(showAll)))
        menu.addItem(item("隐藏全部", #selector(hideAll)))
        menu.addItem(.separator())
        menu.addItem(withTitle: "退出Sticky", action: #selector(NSApplication.terminate(_:)), keyEquivalent: "q")
        status.menu = menu
        if FileManager.default.fileExists(atPath: dataURL.path) {
            do {
                let stored = try JSONDecoder().decode([Note].self, from: Data(contentsOf: dataURL))
                stored.forEach { create($0) }
            } catch {
                try? FileManager.default.copyItem(at: dataURL, to: folder.appendingPathComponent("notes-unreadable-\(Int(Date().timeIntervalSince1970)).json"))
                let alert = NSAlert(); alert.messageText = "原便签文件无法读取"; alert.informativeText = "已尝试保留原文件副本，本次将打开空白便签。"; alert.runModal()
            }
        }
        if notes.isEmpty { newNote() }
        NSApp.activate(ignoringOtherApps: true)
    }
    func item(_ title: String, _ action: Selector, key: String = "") -> NSMenuItem {
        let result = NSMenuItem(title: title, action: action, keyEquivalent: key); result.target = self; return result
    }
    @objc func newNote() {
        var note = Note()
        if let screen = NSScreen.main {
            note.x = screen.visibleFrame.midX - 170 + Double(notes.count % 5) * 22
            note.y = screen.visibleFrame.midY - 130 - Double(notes.count % 5) * 22
        }
        create(note); changed()
    }
    func create(_ note: Note) { let window = NoteWindow(owner: self, note: note); notes.append(window); window.showSavedState() }
    @objc func showAll() { notes.forEach { $0.expand() } }
    @objc func hideAll() { _ = save(); notes.forEach { $0.hideNote() } }
    func changed() {
        pending?.cancel()
        let task = DispatchWorkItem { [weak self] in _ = self?.save() }
        pending = task; DispatchQueue.main.asyncAfter(deadline: .now() + 0.6, execute: task)
    }
    @discardableResult func save() -> Bool {
        pending?.cancel()
        do {
            try FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
            let encoder = JSONEncoder(); encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
            try encoder.encode(notes.map { $0.snapshot() }).write(to: dataURL, options: .atomic)
            saveFailed = false; return true
        } catch {
            if !saveFailed {
                saveFailed = true
                let alert = NSAlert(); alert.messageText = "便签暂时无法保存"; alert.informativeText = "请检查磁盘空间和文件权限，内容仍保留在窗口中。\n\(error.localizedDescription)"; alert.runModal()
            }
            return false
        }
    }
    func remove(_ window: NoteWindow) {
        if !window.editor.string.isEmpty {
            let alert = NSAlert(); alert.messageText = "删除这张便签？"; alert.informativeText = "便签中的文字会被删除。"; alert.addButton(withTitle: "取消"); alert.addButton(withTitle: "删除")
            if alert.runModal() != .alertSecondButtonReturn { return }
        }
        guard let index = notes.firstIndex(where: { $0 === window }) else { return }
        notes.remove(at: index)
        if save() { window.hideNote() } else { notes.insert(window, at: index) }
    }
    func applicationShouldTerminate(_ sender: NSApplication) -> NSApplication.TerminateReply { save() ? .terminateNow : .terminateCancel }
    func applicationShouldTerminateAfterLastWindowClosed(_ sender: NSApplication) -> Bool { false }
    func applicationShouldHandleReopen(_ sender: NSApplication, hasVisibleWindows flag: Bool) -> Bool { showAll(); return true }
}

final class ColorDot: NSButton {
    var swatch = NSColor.white
    var selected = false
    override func draw(_ dirtyRect: NSRect) {
        let circle = bounds.insetBy(dx: 4, dy: 4)
        swatch.setFill(); NSBezierPath(ovalIn: circle).fill()
        NSColor.black.withAlphaComponent(0.12).setStroke(); NSBezierPath(ovalIn: circle).stroke()
        if selected {
            NSColor.labelColor.setStroke()
            let ring = NSBezierPath(ovalIn: bounds.insetBy(dx: 1, dy: 1)); ring.lineWidth = 1.5; ring.stroke()
        }
    }
}

final class NoteSurface: NSView {
    var pixel = false
    override func draw(_ dirtyRect: NSRect) {
        guard pixel else { return }
        NSColor(srgbRed: 0.37, green: 0.41, blue: 0.8, alpha: 0.5).setFill()
        for x in stride(from: 5, to: Int(bounds.width), by: 8) {
            for y in stride(from: max(0, Int(bounds.height) - 38), to: Int(bounds.height), by: 8) {
                NSRect(x: x, y: y, width: 2, height: 2).fill()
            }
        }
        NSColor(srgbRed: 0.5, green: 0.54, blue: 0.95, alpha: 1).setStroke()
        let border = NSBezierPath(rect: bounds.insetBy(dx: 1,dy: 1)); border.lineWidth = 2; border.stroke()
    }
}

final class NoteWindow: NSPanel, NSWindowDelegate, NSTextViewDelegate {
    override var canBecomeKey: Bool { true }
    override var canBecomeMain: Bool { false }
    unowned let owner: NotesApp
    var note: Note
    let editor = NSTextView()
    let pin = NSButton()
    let settings = NSButton()
    let footer = NSTextField(labelWithString: "自动保存 · ⌘N 新建")
    let popover = NSPopover()
    let opacityLabel = NSTextField(labelWithString: "")
    let opacitySlider = NSSlider(value: 100, minValue: 30, maxValue: 100, target: nil, action: nil)
    let styleSelect = NSPopUpButton()
    let layerSelect = NSPopUpButton()
    let lockButton = NSButton(checkboxWithTitle: "锁定位置和大小", target: nil, action: nil)
    var dots: [ColorDot] = []
    var bubble: BubbleWindow?
    let colors: [NSColor] = [
        NSColor(red: 1, green: 0.953, blue: 0.745, alpha: 1),
        NSColor(red: 0.867, green: 0.937, blue: 0.875, alpha: 1),
        NSColor(red: 0.871, green: 0.918, blue: 0.984, alpha: 1),
        NSColor(red: 0.961, green: 0.878, blue: 0.914, alpha: 1),
        NSColor(red: 0.91, green: 0.88, blue: 0.98, alpha: 1),
        NSColor(red: 0.97, green: 0.97, blue: 0.95, alpha: 1)]
    var selectedStyle: String { ["classic", "minimal", "pixel"].contains(note.style ?? "") ? note.style! : "classic" }
    var currentColor: NSColor {
        if selectedStyle == "pixel" { return NSColor(srgbRed: 0.055, green: 0.065, blue: 0.11, alpha: 1) }
        if selectedStyle == "minimal" { return NSColor(srgbRed: 0.97, green: 0.98, blue: 0.99, alpha: 1) }
        if let c = note.customColor, c.count == 3 { return NSColor(srgbRed: c[0], green: c[1], blue: c[2], alpha: 1) }
        return colors[max(0, min(note.color, colors.count - 1))]
    }
    init(owner: NotesApp, note: Note) {
        self.owner = owner; self.note = note
        super.init(contentRect: NSRect(x: note.x, y: note.y, width: max(300, note.width), height: max(220, note.height)), styleMask: [.titled, .closable, .resizable, .nonactivatingPanel], backing: .buffered, defer: false)
        title = "Sticky"; titlebarAppearsTransparent = true; isReleasedWhenClosed = false
        appearance = NSAppearance(named: .aqua); minSize = NSSize(width: 300, height: 240)
        // Keep the panel editable without activating the app or leaving a full-screen Space.
        hidesOnDeactivate = false; becomesKeyOnlyIfNeeded = false
        collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary]
        let root = NoteSurface(); contentView = root
        let add = icon("plus", "新建便签", #selector(addNote))
        configure(pin, "pin.fill", "置顶", #selector(togglePin))
        configure(settings, "slider.horizontal.3", "外观与层级", #selector(openSettings))
        let ball = icon("smallcircle.filled.circle", "缩成悬浮球", #selector(collapse))
        let trash = icon("trash", "删除便签", #selector(deleteNote))
        let close = icon("xmark", "关闭便签（保留内容）", #selector(closeNote))
        let spacer = NSView(); spacer.setContentHuggingPriority(.defaultLow, for: .horizontal)
        let toolbar = NSStackView(views: [add, pin, settings, spacer, ball, trash, close]); toolbar.spacing = 6
        let scroll = NSScrollView(); scroll.hasVerticalScroller = true; scroll.autohidesScrollers = true
        editor.isRichText = false; editor.allowsUndo = true; editor.font = .systemFont(ofSize: 17)
        editor.textContainerInset = NSSize(width: 14, height: 12)
        editor.isVerticallyResizable = true; editor.isHorizontallyResizable = false
        editor.autoresizingMask = [.width]; editor.textContainer?.widthTracksTextView = true
        editor.minSize = .zero; editor.maxSize = NSSize(width: CGFloat.greatestFiniteMagnitude, height: CGFloat.greatestFiniteMagnitude)
        editor.string = note.text; editor.delegate = self; scroll.documentView = editor
        footer.font = .systemFont(ofSize: 11)
        for view in [toolbar, scroll, footer] { view.translatesAutoresizingMaskIntoConstraints = false; root.addSubview(view) }
        NSLayoutConstraint.activate([
            toolbar.topAnchor.constraint(equalTo: root.topAnchor, constant: 5), toolbar.leadingAnchor.constraint(equalTo: root.leadingAnchor, constant: 10), toolbar.trailingAnchor.constraint(equalTo: root.trailingAnchor, constant: -10), toolbar.heightAnchor.constraint(equalToConstant: 30),
            scroll.topAnchor.constraint(equalTo: toolbar.bottomAnchor, constant: 5), scroll.leadingAnchor.constraint(equalTo: root.leadingAnchor, constant: 2), scroll.trailingAnchor.constraint(equalTo: root.trailingAnchor, constant: -2), scroll.bottomAnchor.constraint(equalTo: footer.topAnchor, constant: -7),
            footer.leadingAnchor.constraint(equalTo: root.leadingAnchor, constant: 16), footer.bottomAnchor.constraint(equalTo: root.bottomAnchor, constant: -10)
        ])
        buildSettings(); refresh(); keepOnScreen(); delegate = self; makeFirstResponder(editor)
    }
    func configure(_ button: NSButton, _ symbol: String, _ label: String, _ action: Selector) {
        button.image = NSImage(systemSymbolName: symbol, accessibilityDescription: label)
        button.title = ""; button.imagePosition = .imageOnly; button.bezelStyle = .texturedRounded; button.isBordered = false
        button.toolTip = label; button.setAccessibilityLabel(label); button.target = self; button.action = action
        button.widthAnchor.constraint(equalToConstant: 28).isActive = true
        button.heightAnchor.constraint(equalToConstant: 28).isActive = true
    }
    func icon(_ symbol: String, _ label: String, _ action: Selector) -> NSButton {
        let button = NSButton(); configure(button, symbol, label, action); return button
    }
    func buildSettings() {
        let controller = NSViewController(); controller.view = NSView(frame: NSRect(x: 0, y: 0, width: 300, height: 390))
        let stack = NSStackView(); stack.orientation = .vertical; stack.alignment = .leading; stack.spacing = 13
        stack.translatesAutoresizingMaskIntoConstraints = false; controller.view.addSubview(stack)
        NSLayoutConstraint.activate([stack.leadingAnchor.constraint(equalTo: controller.view.leadingAnchor, constant: 18), stack.trailingAnchor.constraint(equalTo: controller.view.trailingAnchor, constant: -18), stack.topAnchor.constraint(equalTo: controller.view.topAnchor, constant: 18)])
        let heading = NSTextField(labelWithString: "外观与层级"); heading.font = .boldSystemFont(ofSize: 14); stack.addArrangedSubview(heading)
        let styleLabel = NSTextField(labelWithString: "便签样式 · 每张独立保存")
        styleLabel.font = .systemFont(ofSize: 12); stack.addArrangedSubview(styleLabel)
        styleSelect.addItems(withTitles: ["经典纸条", "极简白", "蓝紫像素"])
        styleSelect.target = self; styleSelect.action = #selector(changeStyle)
        styleSelect.setAccessibilityLabel("便签样式"); stack.addArrangedSubview(styleSelect)
        let palette = NSStackView(); palette.spacing = 5
        for (i, color) in colors.enumerated() {
            let dot = ColorDot(); dot.swatch = color; dot.tag = i; dot.target = self; dot.action = #selector(pickColor(_:)); dot.isBordered = false
            dot.setAccessibilityLabel(["暖黄", "浅绿", "浅蓝", "淡粉", "浅紫", "纸白"][i]); dot.toolTip = ["暖黄", "浅绿", "浅蓝", "淡粉", "浅紫", "纸白"][i]
            dot.widthAnchor.constraint(equalToConstant: 28).isActive = true; dot.heightAnchor.constraint(equalToConstant: 28).isActive = true
            dots.append(dot); palette.addArrangedSubview(dot)
        }
        palette.addArrangedSubview(icon("paintpalette", "自定义颜色", #selector(customColor)))
        stack.addArrangedSubview(palette)
        opacitySlider.target = self; opacitySlider.action = #selector(changeOpacity); opacitySlider.isContinuous = true
        opacitySlider.setAccessibilityLabel("不透明度")
        opacitySlider.widthAnchor.constraint(equalToConstant: 254).isActive = true
        stack.addArrangedSubview(opacityLabel); stack.addArrangedSubview(opacitySlider)
        layerSelect.addItems(withTitles: ["普通窗口层", "始终置顶层"]); layerSelect.target = self; layerSelect.action = #selector(changeLayer)
        layerSelect.setAccessibilityLabel("窗口层级"); stack.addArrangedSubview(layerSelect)
        let front = NSButton(title: "本层最前", target: self, action: #selector(bringFront))
        let back = NSButton(title: "本层最后", target: self, action: #selector(sendBack))
        front.bezelStyle = .rounded; back.bezelStyle = .rounded
        let order = NSStackView(views: [front, back]); order.spacing = 8; stack.addArrangedSubview(order)
        lockButton.target = self; lockButton.action = #selector(toggleLock); stack.addArrangedSubview(lockButton)
        popover.contentViewController = controller; popover.contentSize = NSSize(width: 300, height: 390); popover.behavior = .transient
    }
    func snapshot() -> Note {
        note.text = editor.string
        let rect = contentRect(forFrameRect: frame)
        note.x = rect.origin.x; note.y = rect.origin.y; note.width = rect.width; note.height = rect.height
        if let b = bubble { note.ballX = b.frame.minX; note.ballY = b.frame.minY }
        return note
    }
    func keepOnScreen() {
        let target = NSScreen.screens.first(where: { $0.visibleFrame.intersects(frame) }) ?? NSScreen.main
        guard let area = target?.visibleFrame else { return }
        var rect = frame; rect.size.width = min(rect.width, area.width); rect.size.height = min(rect.height, area.height)
        rect.origin.x = max(area.minX, min(rect.minX, area.maxX - rect.width)); rect.origin.y = max(area.minY, min(rect.minY, area.maxY - rect.height))
        setFrame(rect, display: true)
    }
    func refresh() {
        appearance = NSAppearance(named: selectedStyle == "pixel" ? .darkAqua : .aqua)
        let color = currentColor; backgroundColor = color; editor.backgroundColor = color; editor.enclosingScrollView?.backgroundColor = color
        let rgb = color.usingColorSpace(.sRGB) ?? color
        let dark = (rgb.redComponent * 0.2126 + rgb.greenComponent * 0.7152 + rgb.blueComponent * 0.0722) < 0.4
        let ink: NSColor = selectedStyle == "pixel" ? NSColor(srgbRed: 0.72, green: 0.74, blue: 1, alpha: 1) : (dark ? .white : NSColor(white: 0.2, alpha: 1))
        editor.font = selectedStyle == "pixel" ? .monospacedSystemFont(ofSize: 17, weight: .regular) : .systemFont(ofSize: 17)
        if let surface = contentView as? NoteSurface { surface.pixel = selectedStyle == "pixel"; surface.needsDisplay = true }
        styleSelect.selectItem(at: ["classic", "minimal", "pixel"].firstIndex(of: selectedStyle) ?? 0)
        editor.textColor = ink; editor.insertionPointColor = ink; footer.textColor = ink.withAlphaComponent(0.65)
        contentView?.subviews.compactMap { $0 as? NSStackView }.forEach { row in row.arrangedSubviews.compactMap { $0 as? NSButton }.forEach { $0.contentTintColor = ink } }
        level = note.pinned ? .floating : .normal; alphaValue = max(0.3, min(1, note.opacity ?? 1))
        pin.image = NSImage(systemSymbolName: note.pinned ? "pin.fill" : "pin", accessibilityDescription: note.pinned ? "取消置顶" : "置顶")
        pin.toolTip = note.pinned ? "已置顶 · 点击取消" : "置顶"; pin.setAccessibilityLabel(note.pinned ? "取消置顶" : "置顶")
        isMovable = !note.locked
        if note.locked { styleMask.remove(.resizable) } else { styleMask.insert(.resizable) }
        title = note.locked ? "Sticky · 已锁定" : "Sticky"
        opacityLabel.stringValue = "不透明度  \(Int(alphaValue * 100))%"
        opacitySlider.doubleValue = alphaValue * 100; layerSelect.selectItem(at: note.pinned ? 1 : 0)
        lockButton.state = note.locked ? .on : .off
        for (index, dot) in dots.enumerated() { dot.selected = note.customColor == nil && index == note.color; dot.needsDisplay = true }
        bubble?.level = note.pinned ? .floating : .normal
        bubble?.contentView?.needsDisplay = true
    }
    func showSavedState() { if note.collapsed == true { collapse() } else { makeKeyAndOrderFront(nil) } }
    func hideNote() { popover.close(); bubble?.orderOut(nil); orderOut(nil) }
    @objc func expand() {
        bubble?.orderOut(nil); note.collapsed = false; keepOnScreen(); makeKeyAndOrderFront(nil); owner.changed()
    }
    @objc func collapse() {
        popover.close(); note.collapsed = true
        if bubble == nil { bubble = BubbleWindow(noteWindow: self) }
        bubble?.keepOnScreen(); bubble?.orderFrontRegardless(); orderOut(nil); owner.changed()
    }
    @objc func closeNote() { hideNote(); owner.changed(); _ = owner.save() }
    @objc func deleteNote() { popover.close(); owner.remove(self) }
    @objc func addNote() { owner.newNote() }
    @objc func togglePin() { note.pinned.toggle(); refresh(); owner.changed() }
    @objc func toggleLock() { note.locked.toggle(); refresh(); owner.changed() }
    @objc func openSettings() { if popover.isShown { popover.close() } else { popover.show(relativeTo: settings.bounds, of: settings, preferredEdge: .maxY) } }
    @objc func changeStyle() { note.style = ["classic", "minimal", "pixel"][styleSelect.indexOfSelectedItem]; refresh(); owner.changed() }
    @objc func pickColor(_ sender: NSButton) { note.style = "classic"; note.color = sender.tag; note.customColor = nil; refresh(); owner.changed() }
    @objc func customColor() {
        let panel = NSColorPanel.shared; panel.color = currentColor; panel.showsAlpha = false
        panel.setTarget(self); panel.setAction(#selector(colorChanged(_:))); panel.isContinuous = true
        popover.close(); panel.orderFront(nil)
    }
    @objc func colorChanged(_ sender: NSColorPanel) {
        guard let color = sender.color.usingColorSpace(.sRGB) else { return }
        note.style = "classic"; note.customColor = [color.redComponent, color.greenComponent, color.blueComponent]; refresh(); owner.changed()
    }
    @objc func changeOpacity() { note.opacity = opacitySlider.doubleValue / 100; refresh(); owner.changed() }
    @objc func changeLayer() { note.pinned = layerSelect.indexOfSelectedItem == 1; refresh(); owner.changed() }
    @objc func bringFront() { popover.close(); orderFrontRegardless() }
    @objc func sendBack() { popover.close(); orderBack(nil) }
    func textDidChange(_ notification: Notification) { owner.changed() }
    func windowDidMove(_ notification: Notification) { owner.changed() }
    func windowDidResize(_ notification: Notification) { owner.changed() }
    func windowDidResignKey(_ notification: Notification) { _ = owner.save() }
    func windowShouldClose(_ sender: NSWindow) -> Bool { closeNote(); return false }
}

final class BubbleWindow: NSPanel {
    unowned let noteWindow: NoteWindow
    init(noteWindow: NoteWindow) {
        self.noteWindow = noteWindow
        let origin = NSPoint(x: noteWindow.note.ballX ?? noteWindow.frame.maxX - 60, y: noteWindow.note.ballY ?? noteWindow.frame.maxY - 60)
        super.init(contentRect: NSRect(origin: origin, size: NSSize(width: 48, height: 48)), styleMask: [.borderless, .nonactivatingPanel], backing: .buffered, defer: false)
        isOpaque = false; backgroundColor = .clear; hasShadow = true; level = noteWindow.note.pinned ? .floating : .normal; isReleasedWhenClosed = false
        hidesOnDeactivate = false; collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary]
        let view = BubbleView(); view.noteWindow = noteWindow; contentView = view
        view.toolTip = "单击展开 · 拖动移动 · 右键关闭"
        view.setAccessibilityElement(true); view.setAccessibilityRole(.button); view.setAccessibilityLabel("展开Sticky")
    }
    func keepOnScreen() {
        let area = (NSScreen.screens.first { $0.visibleFrame.intersects(frame) } ?? NSScreen.main)?.visibleFrame
        guard let area = area else { return }
        setFrameOrigin(NSPoint(x: max(area.minX, min(frame.minX, area.maxX - frame.width)), y: max(area.minY, min(frame.minY, area.maxY - frame.height))))
    }
}
final class BubbleView: NSView {
    weak var noteWindow: NoteWindow?
    var start = NSPoint.zero; var origin = NSPoint.zero; var moved = false
    override func draw(_ dirtyRect: NSRect) {
        let pixel = noteWindow?.selectedStyle == "pixel"
        let face = bounds.insetBy(dx: 4, dy: 4)
        let shape = NSBezierPath(roundedRect: face, xRadius: pixel ? 2 : 13, yRadius: pixel ? 2 : 13)
        (noteWindow?.currentColor ?? .white).setFill(); shape.fill()
        let ink = pixel ? NSColor(srgbRed: 0.64, green: 0.67, blue: 1, alpha: 1) : NSColor(white: 0.25, alpha: 1)
        let color = noteWindow?.currentColor.usingColorSpace(.sRGB) ?? .white
        let dark = color.redComponent + color.greenComponent + color.blueComponent < 1.2
        let accent = dark && !pixel ? NSColor.white : ink
        accent.withAlphaComponent(0.35).setStroke(); shape.lineWidth = pixel ? 2 : 1; shape.stroke()
        accent.setStroke(); accent.setFill()
        if pixel {
            let glyph = ["11111", "10001", "10101", "10101", "10001", "11111"]
            for (y, row) in glyph.enumerated() { for (x, cell) in row.enumerated() where cell == "1" {
                NSRect(x: 16 + x * 3, y: 30 - y * 3, width: 3, height: 3).fill()
            }}
            NSRect(x: 33, y: 11, width: 3, height: 3).fill()
        } else {
            let paper = NSBezierPath(roundedRect: NSRect(x: 15, y: 13, width: 18, height: 23), xRadius: 3, yRadius: 3)
            paper.lineWidth = 1.6; paper.stroke()
            let lines = NSBezierPath(); lines.lineWidth = 1.6
            for (y, width) in [(29,10), (24,10), (19,6)] { lines.move(to: NSPoint(x: 19,y: y)); lines.line(to: NSPoint(x: 19+width,y: y)) }; lines.stroke()
        }
    }
    override func mouseDown(with event: NSEvent) { start = NSEvent.mouseLocation; origin = window?.frame.origin ?? .zero; moved = false }
    override func mouseDragged(with event: NSEvent) {
        let point = NSEvent.mouseLocation; let dx = point.x-start.x; let dy = point.y-start.y
        if abs(dx)+abs(dy)>3 { moved = true }
        if noteWindow?.note.locked != true { window?.setFrameOrigin(NSPoint(x: origin.x+dx, y: origin.y+dy)) }
    }
    override func mouseUp(with event: NSEvent) {
        if moved { (window as? BubbleWindow)?.keepOnScreen(); noteWindow?.owner.changed() } else { noteWindow?.expand() }
    }
    override func rightMouseDown(with event: NSEvent) {
        guard let note = noteWindow else { return }
        let menu = NSMenu()
        for (title, action) in [("展开便签", #selector(NoteWindow.expand)), ("关闭（保留内容）", #selector(NoteWindow.closeNote)), ("删除便签…", #selector(NoteWindow.deleteNote))] {
            let item = NSMenuItem(title: title, action: action, keyEquivalent: ""); item.target = note; menu.addItem(item)
        }
        NSMenu.popUpContextMenu(menu, with: event, for: self)
    }
    override func accessibilityPerformPress() -> Bool { noteWindow?.expand(); return true }
}

let app = NSApplication.shared
let delegate = NotesApp()
app.setActivationPolicy(.regular)
app.delegate = delegate
app.run()
