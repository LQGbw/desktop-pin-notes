import AppKit
import Carbon
import ApplicationServices


enum Loc {
    static var language:String { UserDefaults.standard.string(forKey:"StickyLanguage") ?? "zh-Hans" }
    static let english:[String:String] = [
        "辅助功能权限尚未生效": "Accessibility permission is not active",
        "如果已经开启，可能授权的是更新前的 Sticky。请在辅助功能列表移除旧条目，再添加下面这份应用并开启权限，然后退出并重新打开 Sticky。": "If already enabled, the permission may belong to an earlier build. Remove the old Sticky entry, add the app below, enable access, then quit and reopen Sticky.",
        "窗口": "Window",
        "选择要跟随的 App": "Choose an app to follow",
        "选择要绑定的窗口": "Choose a window to attach to",
        "没有读取到可用窗口。请打开一个普通窗口；如果已经打开，请检查权限是否授予了当前这份 Sticky。无需全屏。": "No available windows were found. Open a normal window; if one is already open, check that permission was granted to this copy of Sticky. Full screen is not required.",
        "绑定": "Attach",
        "跟随 App：": "Following app: ",
        "绑定窗口：": "Attached window: ",

        "绑定窗口…": "Attach to a window…",
        "跟随 App…": "Follow an app…",
        "取消窗口跟随": "Detach from window",
        "需要辅助功能权限": "Accessibility permission needed",
        "请在系统设置的隐私与安全性 → 辅助功能中允许 Sticky，随后重新选择绑定。仅用于读取窗口位置。": "Allow Sticky in System Settings > Privacy & Security > Accessibility, then choose Attach again. Used only to read window geometry.",
        "打开系统设置": "Open System Settings",
        "请在 10 秒内切换到目标窗口": "Switch to the target window within 10 seconds",
        "未选择目标，请重试": "No target selected. Try again.",
        "跟随：": "Following: ",

        "退出Sticky": "Quit Sticky",
        "便签": "Notes",
        "新建便签": "New note",
        "显示全部": "Show all",
        "隐藏全部": "Hide all",
        "编辑": "Edit",
        "撤销": "Undo",
        "重做": "Redo",
        "剪切": "Cut",
        "复制": "Copy",
        "粘贴": "Paste",
        "全选": "Select all",
        "原便签文件无法读取": "Cannot read saved notes",
        "已尝试保留原文件副本，本次将打开空白便签。": "A backup was attempted. A blank note will open.",
        "便签暂时无法保存": "Cannot save notes",
        "删除这张便签？": "Delete this note?",
        "便签中的文字会被删除。": "The text in this note will be deleted.",
        "取消": "Cancel",
        "删除": "Delete",
        "自动保存": "Autosaved",
        "便签颜色": "Note color",
        "雾蓝": "Misty blue",
        "薄荷": "Mint",
        "蜜桃": "Peach",
        "玫粉": "Rose",
        "暖白": "Warm white",
        "冷灰": "Cool gray",
        "暖橙": "Warm orange",
        "湖蓝": "Lake blue",
        "淡紫": "Lavender",
        "烟灰": "Smoke",
        "外观": "Appearance",
        "取消置顶": "Unpin",
        "缩成悬浮球": "Collapse to icon",
        "关闭便签（保留内容）": "Hide note (keep content)",
        "经典纸条": "Classic paper",
        "点阵": "Dots",
        "铅笔素描": "Pencil sketch",
        "水彩": "Watercolor",
        "泡泡玻璃": "Bubble glass",
        "便签样式": "Note style",
        "暖黄": "Warm yellow",
        "浅绿": "Light green",
        "浅蓝": "Light blue",
        "淡粉": "Light pink",
        "浅紫": "Light purple",
        "纸白": "Paper white",
        "自定义颜色": "Custom color",
        "不透明度": "Opacity",
        "便签操作": "Note actions",
        "始终置顶": "Always on top",
        "锁定位置和大小": "Lock position and size",
        "吸附到顶部": "Dock to top",
        "吸附到左侧": "Dock to left",
        "吸附到右侧": "Dock to right",
        "取消贴边吸附": "Detach from edge",
        "本层最前": "Bring forward",
        "本层最后": "Send backward",
        "快捷键与 Markdown": "Shortcuts and Markdown",
        "删除便签…": "Delete note…",
        "随手写，用快捷键排版": "Writing shortcuts",
        "已置顶 · 点击取消": "Pinned · click to unpin",
        "未置顶 · 点击置顶": "Unpinned · click to pin",
        "已置顶": "Pinned",
        "未置顶": "Unpinned",
        "Sticky · 已锁定": "Sticky · Locked",
        "点阵颜色": "Dot color",
        "材质颜色": "Material color",
        "护眼绿": "Soft green",
        "悬停展开 Sticky · 右键取消吸附": "Hover to reveal Sticky · right-click to detach",
        "展开贴边便签": "Reveal docked note",
        "单击展开 · 拖动移动 · 右键关闭": "Click to expand · drag to move · right-click to hide",
        "展开Sticky": "Expand Sticky",
        "展开便签": "Expand note",
        "关闭（保留内容）": "Hide (keep content)",
        "全局快捷键不可用": "Global shortcut unavailable",
        "快捷键可能被占用，请使用菜单栏显示全部。": "Shortcut may be in use. Use Show all in the menu bar or system tray.",
        "语言已保存": "Language saved",
        "重新打开 Sticky 后生效，便签内容已保存。": "Reopen Sticky to apply. Your notes have been saved.",
        "便签已经运行，请在任务栏右下角的托盘里找到黄色便签图标。": "Sticky is already running. Find its icon in the system tray.",
        "Sticky · 双击显示全部": "Sticky · double-click to show all",
        "退出（保留内容）": "Quit (keep content)",
        "便签数据无法读取。将尝试恢复上一次保存的备份；原文件会尽可能保留。": "Cannot read notes. Trying the last backup while preserving the original file.",
        "确定删除这张便签？": "Delete this note?",
        "删除便签": "Delete note",
        "新建便签    Ctrl+N": "New note    Ctrl+N",
        "锁定位置与大小": "Lock position and size",
        "自定义点阵颜色…": "Custom dot color…",
        "显示所有便签": "Show all notes",
        "收起这张（保留内容）": "Hide note (keep content)",
        "删除这张便签…": "Delete this note…",
        "自定义颜色…": "Custom color…",
        "置顶": "Pin",
        "Sticky · 锁定": "Sticky · Locked",
        "展开 Sticky 便签": "Expand Sticky note",
        "⌘ + / −：放大 / 缩小字号\n⌘0：恢复默认字号\n⌘1…6：设置当前行标题，重复按取消\n⌘B / ⌘I：粗体 / 斜体\n⌘`：行内代码\n\n也可直接输入 # 标题、## 二级标题，最多六级；**粗体**、*斜体* 和 `代码` 会实时呈现。标记保留，复制后仍是 Markdown。": "⌘⇧S: Show all notes (global)\n⌘ + / −: Font size\n⌘0: Reset size\n⌘1…6: Toggle heading\n⌘B / ⌘I: Bold / Italic\n⌘`: Inline code\n\n# headings, **bold**, *italic*, `code`. Markdown markers are preserved.",
        "保存失败，内容仍在当前窗口中。请不要退出，检查磁盘空间及文件权限。\n\n": "Cannot save. Notes remain in the window. Check disk space and permissions before quitting.\n\n",
        "Ctrl + / -：放大 / 缩小字号\nCtrl+0：恢复字号\nCtrl+1…6：标题级别，再按取消\nCtrl+B / Ctrl+I：粗体 / 斜体\n\n支持 # 至 ###### 标题、**粗体**、*斜体* 和 `代码`，保留 Markdown 标记。": "Ctrl+Shift+S: Show all notes (global)\nCtrl + / -: Font size\nCtrl+0: Reset size\nCtrl+1…6: Toggle heading\nCtrl+B / Ctrl+I: Bold / Italic\n\n# headings, **bold**, *italic*, `code`. Markdown markers are preserved."
    ]
}
func L(_ text:String) -> String { Loc.language == "en" ? Loc.english[text] ?? text : text }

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
    var fontSize: Double?
    var style: String?
    var opacity: Double?
    var frostColor: [Double]?
    var dotColor: [Double]?
    var customColor: [Double]?
    var edgeDock: String?
    var collapsed: Bool?
    var ballX: Double?
    var ballY: Double?
}

final class NotesApp: NSObject, NSApplicationDelegate {
    var hotKey: EventHotKeyRef?
    var hotKeyHandler: EventHandlerRef?
    @discardableResult func registerHotKey(keyCode:UInt32=UInt32(kVK_ANSI_S), modifiers:UInt32=UInt32(cmdKey | shiftKey)) -> OSStatus {
        var type = EventTypeSpec(eventClass: OSType(kEventClassKeyboard), eventKind: UInt32(kEventHotKeyPressed))
        let installed = InstallEventHandler(GetApplicationEventTarget(), { _, event, context in
            guard let context = context, let event=event else { return OSStatus(eventNotHandledErr) }
            var id=EventHotKeyID()
            guard GetEventParameter(event,EventParamName(kEventParamDirectObject),EventParamType(typeEventHotKeyID),nil,MemoryLayout<EventHotKeyID>.size,nil,&id)==noErr, id.signature==0x53544B59, id.id==1 else { return OSStatus(eventNotHandledErr) }
            Unmanaged<NotesApp>.fromOpaque(context).takeUnretainedValue().showAll()
            return noErr
        }, 1, &type, Unmanaged.passUnretained(self).toOpaque(), &hotKeyHandler)
        let result = installed == noErr ? RegisterEventHotKey(keyCode, modifiers, EventHotKeyID(signature: 0x53544B59, id: 1), GetApplicationEventTarget(), 0, &hotKey) : installed
        if result != noErr {
            let alert=NSAlert(); alert.messageText=L("全局快捷键不可用"); alert.informativeText=L("快捷键可能被占用，请使用菜单栏显示全部。"); alert.runModal()
        }
        return result
    }
    func applicationWillTerminate(_ notification: Notification) {
        if let key=hotKey { UnregisterEventHotKey(key) }
        if let handler=hotKeyHandler { RemoveEventHandler(handler) }
    }
    func languageMenu() -> NSMenuItem {
        let parent=NSMenuItem(title:"Language / 语言",action:nil,keyEquivalent:"")
        let menu=NSMenu(); parent.submenu=menu
        for (code,title) in [("zh-Hans","简体中文"),("en","English")] {
            let entry=item(title,#selector(changeLanguage(_:))); entry.representedObject=code
            entry.state = Loc.language == code ? .on:.off; menu.addItem(entry)
        }
        return parent
    }
    @objc func changeLanguage(_ sender:NSMenuItem) {
        guard let code=sender.representedObject as? String, save() else { return }
        UserDefaults.standard.set(code,forKey:"StickyLanguage")
        let alert=NSAlert(); alert.messageText=L("语言已保存"); alert.informativeText=L("重新打开 Sticky 后生效，便签内容已保存。"); alert.runModal()
    }
    var notes: [NoteWindow] = []
    var status: NSStatusItem!
    var pending: DispatchWorkItem?
    let folder = FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask)[0].appendingPathComponent("DesktopPinNotes")
    var dataURL: URL { folder.appendingPathComponent("notes.json") }
    var saveFailed = false
    func applicationDidFinishLaunching(_ notification: Notification) {
        if let icon = NSImage(named:"StickyIcon") { NSApp.applicationIconImage=icon }
        let main = NSMenu()
        let appItem = NSMenuItem(); main.addItem(appItem)
        let appMenu = NSMenu(); appItem.submenu = appMenu
        appMenu.addItem(withTitle: L("退出Sticky"), action: #selector(NSApplication.terminate(_:)), keyEquivalent: "q")
        let file = NSMenuItem(title: L("便签"), action: nil, keyEquivalent: ""); main.addItem(file)
        let fileMenu = NSMenu(); file.submenu = fileMenu
        fileMenu.addItem(item(L("新建便签"), #selector(newNote), key: "n"))
        fileMenu.addItem(item(L("显示全部"), #selector(showAll)))
        fileMenu.addItem(item(L("隐藏全部"), #selector(hideAll)))
        let edit = NSMenuItem(title: L("编辑"), action: nil, keyEquivalent: ""); main.addItem(edit)
        let editMenu = NSMenu(); edit.submenu = editMenu
        editMenu.addItem(withTitle: L("撤销"), action: Selector(("undo:")), keyEquivalent: "z")
        editMenu.addItem(withTitle: L("剪切"), action: #selector(NSText.cut(_:)), keyEquivalent: "x")
        editMenu.addItem(withTitle: L("复制"), action: #selector(NSText.copy(_:)), keyEquivalent: "c")
        editMenu.addItem(withTitle: L("粘贴"), action: #selector(NSText.paste(_:)), keyEquivalent: "v")
        editMenu.addItem(withTitle: L("全选"), action: #selector(NSText.selectAll(_:)), keyEquivalent: "a")
        NSApp.mainMenu = main
        status = NSStatusBar.system.statusItem(withLength: NSStatusItem.squareLength)
        status.button?.image = NSImage(systemSymbolName: "note.text", accessibilityDescription: "Sticky")
        status.button?.toolTip = "Sticky"
        let menu = NSMenu()
        menu.addItem(item(L("新建便签"), #selector(newNote)))
        menu.addItem(item(L("显示全部"), #selector(showAll)))
        menu.addItem(item(L("隐藏全部"), #selector(hideAll)))
        menu.addItem(.separator())
        menu.addItem(withTitle: L("退出Sticky"), action: #selector(NSApplication.terminate(_:)), keyEquivalent: "q")
        menu.addItem(languageMenu())
        appMenu.addItem(languageMenu())
        status.menu = menu
        registerHotKey()
        if FileManager.default.fileExists(atPath: dataURL.path) {
            do {
                let stored = try JSONDecoder().decode([Note].self, from: Data(contentsOf: dataURL))
                stored.forEach { create($0) }
            } catch {
                try? FileManager.default.copyItem(at: dataURL, to: folder.appendingPathComponent("notes-unreadable-\(Int(Date().timeIntervalSince1970)).json"))
                let alert = NSAlert(); alert.messageText = L("原便签文件无法读取"); alert.informativeText = L("已尝试保留原文件副本，本次将打开空白便签。"); alert.runModal()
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
    @objc func showAll() { if notes.isEmpty { newNote() }; notes.forEach { $0.expand(); $0.level = .floating; $0.dockEditing=true } }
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
                let alert = NSAlert(); alert.messageText = L("便签暂时无法保存"); alert.informativeText = L("便签暂时无法保存") + "\n\(error.localizedDescription)"; alert.runModal()
            }
            return false
        }
    }
    func remove(_ window: NoteWindow) {
        if !window.editor.string.isEmpty {
            let alert = NSAlert(); alert.messageText = L("删除这张便签？"); alert.informativeText = L("便签中的文字会被删除。"); alert.addButton(withTitle: L("取消")); alert.addButton(withTitle: L("删除"))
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

enum Halftone {
    // A quiet, uniform grid: identical radius, spacing and color in every cell.
    static func draw(in rect: NSRect, pitch: CGFloat = 8, ink: NSColor = NSColor(srgbRed: 0.41,green: 0.45,blue: 0.8,alpha: 1)) {
        NSColor(srgbRed: 0.025, green: 0.03, blue: 0.055, alpha: 1).setFill(); rect.fill()
        ink.setFill()
        let path = NSBezierPath()
        for y in stride(from: pitch / 2, to: rect.height, by: pitch) {
            for x in stride(from: pitch / 2, to: rect.width, by: pitch) {
                let radius = pitch * 0.13
                path.appendOval(in: NSRect(x: rect.minX + x - radius, y: rect.minY + y - radius, width: radius * 2, height: radius * 2))
            }
        }
        path.fill()
    }
}
enum StickyLogo {
    static func draw(in rect:NSRect) {
        guard let context=NSGraphicsContext.current?.cgContext else { return }
        context.saveGState(); defer { context.restoreGState() }
        context.translateBy(x:rect.minX,y:rect.minY); context.scaleBy(x:rect.width/100,y:rect.height/100)
        let ink=NSColor(srgbRed:0.11,green:0.23,blue:0.21,alpha:1)
        ink.setFill(); NSBezierPath(roundedRect:NSRect(x:0,y:0,width:100,height:100),xRadius:24,yRadius:24).fill()
        let paper=NSBezierPath(); paper.move(to:NSPoint(x:32,y:79)); paper.line(to:NSPoint(x:68,y:79)); paper.curve(to:NSPoint(x:76,y:71),controlPoint1:NSPoint(x:73,y:79),controlPoint2:NSPoint(x:76,y:76)); paper.line(to:NSPoint(x:76,y:38)); paper.line(to:NSPoint(x:59,y:21)); paper.line(to:NSPoint(x:32,y:21)); paper.curve(to:NSPoint(x:24,y:29),controlPoint1:NSPoint(x:27,y:21),controlPoint2:NSPoint(x:24,y:24)); paper.line(to:NSPoint(x:24,y:71)); paper.curve(to:NSPoint(x:32,y:79),controlPoint1:NSPoint(x:24,y:76),controlPoint2:NSPoint(x:27,y:79)); paper.close()
        NSColor(srgbRed:0.97,green:0.94,blue:0.84,alpha:1).setFill(); paper.fill()
        let fold=NSBezierPath(); fold.move(to:NSPoint(x:59,y:21)); fold.line(to:NSPoint(x:59,y:32)); fold.curve(to:NSPoint(x:65,y:38),controlPoint1:NSPoint(x:59,y:36),controlPoint2:NSPoint(x:61,y:38)); fold.line(to:NSPoint(x:76,y:38)); fold.close()
        NSColor(srgbRed:0.76,green:0.65,blue:0.40,alpha:1).setFill(); fold.fill()
        context.translateBy(x:50,y:55); context.rotate(by:-0.4); context.translateBy(x:-50,y:-55)
        ink.setFill(); NSBezierPath(roundedRect:NSRect(x:42,y:64,width:16,height:6),xRadius:3,yRadius:3).fill()
        NSBezierPath(rect:NSRect(x:46,y:53,width:8,height:13)).fill()
        let head=NSBezierPath(); head.move(to:NSPoint(x:46,y:57)); head.line(to:NSPoint(x:40,y:51)); head.line(to:NSPoint(x:60,y:51)); head.line(to:NSPoint(x:54,y:57)); head.close(); head.fill()
        let pin=NSBezierPath(); pin.move(to:NSPoint(x:50,y:51)); pin.line(to:NSPoint(x:50,y:40)); pin.lineWidth=3; pin.lineCapStyle = .round; ink.setStroke(); pin.stroke()
    }
}

enum NoteMaterial {
    static let atlas: NSImage? = Bundle.main.url(forResource:"material-brush-atlas",withExtension:"png").flatMap { NSImage(contentsOf:$0) }
    static let bubbleShell: NSImage? = Bundle.main.url(forResource:"material-bubble-shell",withExtension:"png").flatMap { NSImage(contentsOf:$0) }
    static func drawBubble(in rect:NSRect,pigment:NSColor) {
        let radius=min(28,min(rect.width,rect.height)*0.27)
        let face=NSBezierPath(roundedRect:rect,xRadius:radius,yRadius:radius)
        face.addClip()
        pigment.blended(withFraction:0.78,of:.white)!.setFill(); face.fill()
        guard let image=bubbleShell else { return }
        // Nine-slice keeps reflection curvature at the corners while the note is resized.
        let capX=image.size.width*0.24,capY=image.size.height*0.24
        let destCap=min(54,min(rect.width,rect.height)*0.40)
        let sx:[CGFloat]=[0,capX,image.size.width-capX,image.size.width]
        let sy:[CGFloat]=[0,capY,image.size.height-capY,image.size.height]
        let dx:[CGFloat]=[rect.minX,rect.minX+destCap,rect.maxX-destCap,rect.maxX]
        let dy:[CGFloat]=[rect.minY,rect.minY+destCap,rect.maxY-destCap,rect.maxY]
        for y in 0..<3 { for x in 0..<3 {
            image.draw(in:NSRect(x:dx[x],y:dy[y],width:dx[x+1]-dx[x],height:dy[y+1]-dy[y]),from:NSRect(x:sx[x],y:sy[y],width:sx[x+1]-sx[x],height:sy[y+1]-sy[y]),operation:.sourceOver,fraction:0.9)
        } }
        if let context=NSGraphicsContext.current?.cgContext {
            context.setBlendMode(.color)
            context.setFillColor(pigment.blended(withFraction:0.78,of:.white)!.cgColor)
            context.fill(rect); context.setBlendMode(.normal)
        }
    }
    static func draw(in rect: NSRect, style: String, tint: NSColor? = nil) {
        let pigment = (tint ?? .systemOrange).usingColorSpace(.sRGB) ?? .systemOrange
        NSGraphicsContext.saveGraphicsState(); defer { NSGraphicsContext.restoreGraphicsState() }
        NSBezierPath(rect:rect).addClip()
        if style == "bubble" { drawBubble(in:rect,pigment:pigment); return }
        pigment.blended(withFraction:style == "engraving" ? 0.94:0.80,of:.white)!.setFill(); rect.fill()
        if style == "engraving" || style == "rain", let image=atlas {
            let half=image.size.width/2
            image.draw(in:rect,from:NSRect(x:style == "engraving" ? 0:half,y:0,width:half,height:image.size.height),operation:.multiply,fraction:style == "engraving" ? 0.90:0.75)
        }
        let radius=min(style == "bubble" ? 24:16,min(rect.width,rect.height)*0.28)
        // Broad, low contrast relief follows the actual material edge, without a decorative frame.
        for i in 0..<8 {
            let inset=CGFloat(i)+0.6
            let edge=NSBezierPath(roundedRect:rect.insetBy(dx:inset,dy:inset),xRadius:max(2,radius-inset),yRadius:max(2,radius-inset))
            edge.lineWidth=1.3
            NSColor.black.withAlphaComponent((style == "engraving" ? 0.045:0.018)*(1-CGFloat(i)/8)).setStroke(); edge.stroke()
        }

    }
}
final class MaterialCanvas: NSView {
    weak var surface: NoteSurface?
    override func hitTest(_ point: NSPoint) -> NSView? { nil }
    override func draw(_ dirtyRect: NSRect) {
        guard let s=surface else { return }
        if ["engraving","rain","bubble"].contains(s.materialStyle) { NoteMaterial.draw(in:bounds,style:s.materialStyle,tint:s.frostColor) }
        else if s.pixel { Halftone.draw(in:bounds,ink:s.dotColor) }
    }
}
final class NoteSurface: NSView {
    let blur=NSVisualEffectView()
    let canvas=MaterialCanvas()
    var pixel=false { didSet { canvas.needsDisplay=true } }
    var materialStyle="classic" { didSet { layer?.cornerRadius=materialStyle == "bubble" ? 28:16; blur.isHidden=true; canvas.needsDisplay=true } }
    var frostColor=NSColor.systemOrange { didSet { canvas.needsDisplay=true } }
    var dotColor=NSColor.systemBlue { didSet { canvas.needsDisplay=true } }
    override init(frame:NSRect) {
        super.init(frame:frame)
        wantsLayer=true; layer?.cornerRadius=16; layer?.masksToBounds=true
        blur.blendingMode = .behindWindow; blur.material = .underWindowBackground; blur.state = .active
        canvas.surface=self
        for view in [blur,canvas] { view.frame=bounds; view.autoresizingMask=[.width,.height]; addSubview(view) }
    }
    required init?(coder:NSCoder) { fatalError("init(coder:) has not been implemented") }
}

final class MaterialButton: NSButton {
    var materialStyle = "classic"
    var pigment = NSColor.systemOrange
    override func draw(_ dirtyRect: NSRect) {
        // Toolbar icons sit on the continuous note surface, not miniature note skins.
        if isHighlighted {
            NSColor.black.withAlphaComponent(0.07).setFill()
            NSBezierPath(roundedRect:bounds.insetBy(dx:1,dy:1),xRadius:8,yRadius:8).fill()
        }
        super.draw(dirtyRect)
    }
}

final class MaterialToolbar: NSStackView {
    private var start: NSPoint?
    private var origin = NSPoint.zero
    override func mouseDown(with event:NSEvent) {
        guard let note=window as? NoteWindow, !note.note.locked else { return }
        note.manualDragging=true; start=NSEvent.mouseLocation; origin=note.frame.origin; note.dockEditing=false
    }
    override func mouseDragged(with event:NSEvent) {
        guard let note=window as? NoteWindow, let start=start, !note.note.locked else { return }
        let point=NSEvent.mouseLocation
        note.edgeApplying=true
        note.setFrameOrigin(NSPoint(x:origin.x+point.x-start.x,y:origin.y+point.y-start.y))
        note.edgeApplying=false
    }
    override func mouseUp(with event:NSEvent) {
        (window as? NoteWindow)?.manualDragging=false
        if start != nil { (window as? NoteWindow)?.finishEdgeDrag() }; start=nil
    }
}

final class StickyEditor: NSTextView {
    weak var noteWindow: NoteWindow?
    override func performKeyEquivalent(with event: NSEvent) -> Bool {
        if noteWindow?.handleShortcut(event) == true { return true }
        return super.performKeyEquivalent(with: event)
    }
    override func keyDown(with event: NSEvent) {
        noteWindow?.dockEditing=true
        if noteWindow?.handleShortcut(event) == true { return }
        super.keyDown(with: event)
    }
    @objc func undoNote() { undoManager?.undo() }
    @objc func redoNote() { undoManager?.redo() }
    override func rightMouseDown(with event:NSEvent) {
        if let menu=menu(for:event) { NSMenu.popUpContextMenu(menu,with:event,for:self) }
    }
    override func menu(for event: NSEvent) -> NSMenu? {
        let menu = NSMenu(); menu.autoenablesItems=false; menu.allowsContextMenuPlugIns=false
        if #available(macOS 15.2, *) { menu.automaticallyInsertsWritingToolsItems=false }
        for (title,action) in [(L("撤销"),#selector(undoNote)),(L("重做"),#selector(redoNote)),(L("剪切"),#selector(NSText.cut(_:))),(L("复制"),#selector(NSText.copy(_:))),(L("粘贴"),#selector(NSText.paste(_:))),(L("全选"),#selector(NSText.selectAll(_:)))] {
            let entry=NSMenuItem(title:L(title),action:action,keyEquivalent:""); entry.target=self
            if action == #selector(undoNote) { entry.isEnabled=undoManager?.canUndo == true }
            if action == #selector(redoNote) { entry.isEnabled=undoManager?.canRedo == true }
            menu.addItem(entry)
        }
        if let noteWindow = noteWindow {
            menu.delegate=noteWindow
            menu.addItem(.separator())
            for (title,action) in [(L("绑定窗口…"),#selector(NoteWindow.bindWindow)),(L("跟随 App…"),#selector(NoteWindow.bindApp))] {
                let item=NSMenuItem(title:title,action:action,keyEquivalent:""); item.target=noteWindow; menu.addItem(item)
            }
            menu.addItem(noteWindow.windowMenu())
        }
        return menu
    }
}

final class NoteWindow: NSPanel, NSWindowDelegate, NSTextViewDelegate, NSMenuDelegate {
    override var canBecomeKey: Bool { true }
    override var canBecomeMain: Bool { false }
    unowned let owner: NotesApp
    var note: Note
    let editor = StickyEditor()
    let settings = MaterialButton()
    let pinButton = MaterialButton()
    let footer = NSTextField(labelWithString: L("自动保存"))
    let popover = NSPopover()
    let opacityLabel = NSTextField(labelWithString: "")
    let opacitySlider = NSSlider(value: 100, minValue: 30, maxValue: 100, target: nil, action: nil)
    let styleSelect = NSPopUpButton()
    var dots: [ColorDot] = []
    var follower: WindowFollower?
    var manualDragging=false
    var motionEnabled=true
    var fadeTimer:Timer?
    var fading=false
    var fadeGeneration=0
    var edgeTab: EdgeTabWindow?
    var edgeTimer: Timer?
    var edgeHidden=false
    var contextMenuOpen=false
    var spaceSettlesUntil=Date.distantPast
    var edgeApplying=false
    var edgeDragPending=false
    var dockEditing=false
    var edgeOutsideSince: Date?
    var bubble: BubbleWindow?
    let paletteLabel = NSTextField(labelWithString: L("便签颜色"))
    var paletteRow: NSStackView?
    let colors: [NSColor] = [
        NSColor(red: 1, green: 0.953, blue: 0.745, alpha: 1),
        NSColor(srgbRed: 0.86,green: 0.92,blue: 0.84,alpha: 1),
        NSColor(red: 0.871, green: 0.918, blue: 0.984, alpha: 1),
        NSColor(red: 0.961, green: 0.878, blue: 0.914, alpha: 1),
        NSColor(red: 0.91, green: 0.88, blue: 0.98, alpha: 1),
        NSColor(red: 0.97, green: 0.97, blue: 0.95, alpha: 1)]
    let dotColorNames = [L("雾蓝"), L("薄荷"), L("蜜桃"), L("玫粉"), L("暖白"), L("冷灰")]
    let dotColors: [NSColor] = [
        NSColor(srgbRed: 0.41,green: 0.45,blue: 0.8,alpha: 1),
        NSColor(srgbRed: 0.40,green: 0.72,blue: 0.62,alpha: 1),
        NSColor(srgbRed: 0.82,green: 0.61,blue: 0.43,alpha: 1),
        NSColor(srgbRed: 0.78,green: 0.47,blue: 0.62,alpha: 1),
        NSColor(srgbRed: 0.78,green: 0.77,blue: 0.69,alpha: 1),
        NSColor(srgbRed: 0.51,green: 0.56,blue: 0.63,alpha: 1)]
    var currentDotColor: NSColor {
        guard let c = note.dotColor, c.count == 3, c.allSatisfy({ $0.isFinite && (0...1).contains($0) }) else { return dotColors[0] }
        return NSColor(srgbRed: c[0],green: c[1],blue: c[2],alpha: 1)
    }
    let frostColorNames = [L("暖橙"), L("湖蓝"), L("薄荷"), L("玫粉"), L("淡紫"), L("烟灰")]
    let frostColors: [NSColor] = [
        NSColor(srgbRed: 0.96,green: 0.35,blue: 0.08,alpha: 1),
        NSColor(srgbRed: 0.18,green: 0.54,blue: 0.80,alpha: 1),
        NSColor(srgbRed: 0.22,green: 0.65,blue: 0.47,alpha: 1),
        NSColor(srgbRed: 0.78,green: 0.34,blue: 0.52,alpha: 1),
        NSColor(srgbRed: 0.53,green: 0.40,blue: 0.76,alpha: 1),
        NSColor(srgbRed: 0.43,green: 0.48,blue: 0.52,alpha: 1)]
    var currentFrostColor: NSColor {
        guard let c = note.frostColor, c.count == 3, c.allSatisfy({ $0.isFinite && (0...1).contains($0) }) else { return frostColors[selectedStyle == "engraving" ? 5 : selectedStyle == "rain" ? 1 : selectedStyle == "bubble" ? 4 : 0] }
        return NSColor(srgbRed: c[0],green: c[1],blue: c[2],alpha: 1)
    }
    var isMaterial: Bool { ["engraving", "rain", "bubble"].contains(selectedStyle) }
    var selectedStyle: String { if note.style == "feather" { return "engraving" }; return ["classic", "pixel", "engraving", "rain", "bubble"].contains(note.style ?? "") ? note.style! : "classic" }
    var currentColor: NSColor {
        if selectedStyle == "pixel" { return NSColor(srgbRed: 0.055, green: 0.065, blue: 0.11, alpha: 1) }
        if selectedStyle == "engraving" { return NSColor(srgbRed: 0.96,green: 0.95,blue: 0.9,alpha: 1) }
        if selectedStyle == "rain" { return NSColor(srgbRed: 0.88,green: 0.93,blue: 0.94,alpha: 1) }
        if selectedStyle == "frost" { return NSColor(srgbRed: 0.90,green: 0.91,blue: 0.89,alpha: 1) }
        if let c = note.customColor, c.count == 3 { return NSColor(srgbRed: c[0], green: c[1], blue: c[2], alpha: 1) }
        return colors[max(0, min(note.color, colors.count - 1))]
    }
    init(owner: NotesApp, note: Note) {
        self.owner = owner
        var migrated = note
        if migrated.style == "minimal" { migrated.style = "classic"; migrated.color = 1; migrated.customColor = nil }
        if migrated.style == "frost" { migrated.style = "classic"; migrated.color = 5; migrated.customColor = nil }
        if !["top","left","right"].contains(migrated.edgeDock ?? "") { migrated.edgeDock=nil }
        self.note = migrated
        super.init(contentRect: NSRect(x: note.x, y: note.y, width: max(300, note.width), height: max(220, note.height)), styleMask: [.titled, .closable, .resizable, .nonactivatingPanel, .fullSizeContentView], backing: .buffered, defer: false)
        title = "Sticky"; titlebarAppearsTransparent = true; titleVisibility = .hidden; isReleasedWhenClosed = false
        for kind in [NSWindow.ButtonType.closeButton,.miniaturizeButton,.zoomButton] { standardWindowButton(kind)?.isHidden=true }
        isMovableByWindowBackground=false; isMovable=false
        appearance = NSAppearance(named: .aqua); minSize = NSSize(width: 300, height: 240)
        // Keep the panel editable without activating the app or leaving a full-screen Space.
        hidesOnDeactivate = false; becomesKeyOnlyIfNeeded = false
        collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary, .fullScreenDisallowsTiling]
        NSWorkspace.shared.notificationCenter.addObserver(self,selector:#selector(activeSpaceChanged),name:NSWorkspace.activeSpaceDidChangeNotification,object:nil)
        let root = NoteSurface(); contentView = root
        let add = icon("plus", L("新建便签"), #selector(addNote))
        configure(settings, "slider.horizontal.3", L("外观"), #selector(openSettings))
        configure(pinButton, "pin.fill", L("取消置顶"), #selector(togglePin))
        let ball = icon("smallcircle.filled.circle", L("缩成悬浮球"), #selector(collapse))
        let close = icon("xmark", L("关闭便签（保留内容）"), #selector(closeNote))
        let spacer = NSView(); spacer.setContentHuggingPriority(.defaultLow, for: .horizontal)
        let toolbar = MaterialToolbar(views: [add, settings, spacer, pinButton, ball, close]); toolbar.spacing = 6
        let scroll = NSScrollView(); scroll.hasVerticalScroller = true; scroll.autohidesScrollers = true
        editor.noteWindow = self
        editor.isAutomaticQuoteSubstitutionEnabled = false; editor.isAutomaticDashSubstitutionEnabled = false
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
        NotificationCenter.default.addObserver(self,selector:#selector(edgeScreenChanged),name:NSApplication.didChangeScreenParametersNotification,object:nil)
    }
    func configure(_ button: NSButton, _ symbol: String, _ label: String, _ action: Selector) {
        button.image = NSImage(systemSymbolName: symbol, accessibilityDescription: label)
        button.title = ""; button.imagePosition = .imageOnly; button.bezelStyle = .texturedRounded; button.isBordered = false
        button.toolTip = label; button.setAccessibilityLabel(label); button.target = self; button.action = action
        button.widthAnchor.constraint(equalToConstant: 28).isActive = true
        button.heightAnchor.constraint(equalToConstant: 28).isActive = true
    }
    func icon(_ symbol: String, _ label: String, _ action: Selector) -> NSButton {
        let button = MaterialButton(); configure(button, symbol, label, action); return button
    }
    func buildSettings() {
        let controller = NSViewController()
        controller.view = NSView(frame: NSRect(x: 0,y: 0,width: 270,height: 196))
        let stack = NSStackView(); stack.orientation = .vertical; stack.alignment = .leading; stack.spacing = 12
        stack.translatesAutoresizingMaskIntoConstraints = false; controller.view.addSubview(stack)
        NSLayoutConstraint.activate([stack.leadingAnchor.constraint(equalTo: controller.view.leadingAnchor, constant: 16), stack.trailingAnchor.constraint(equalTo: controller.view.trailingAnchor, constant: -16), stack.topAnchor.constraint(equalTo: controller.view.topAnchor, constant: 14)])
        styleSelect.addItems(withTitles: [L("经典纸条"), L("点阵"), L("铅笔素描"), L("水彩"), L("泡泡玻璃")])
        styleSelect.target = self; styleSelect.action = #selector(changeStyle); styleSelect.setAccessibilityLabel(L("便签样式"))
        styleSelect.widthAnchor.constraint(equalToConstant: 238).isActive = true
        stack.addArrangedSubview(styleSelect)
        paletteLabel.font = .systemFont(ofSize: 11); stack.addArrangedSubview(paletteLabel)
        let palette = NSStackView(); paletteRow = palette; palette.spacing = 4
        for (i, color) in colors.enumerated() {
            let dot = ColorDot(); dot.swatch = color; dot.tag = i; dot.target = self; dot.action = #selector(pickColor(_:)); dot.isBordered = false
            let label = [L("暖黄"), L("浅绿"), L("浅蓝"), L("淡粉"), L("浅紫"), L("纸白")][i]
            dot.setAccessibilityLabel(label); dot.toolTip = label
            dot.widthAnchor.constraint(equalToConstant: 28).isActive = true; dot.heightAnchor.constraint(equalToConstant: 28).isActive = true
            dots.append(dot); palette.addArrangedSubview(dot)
        }
        palette.addArrangedSubview(icon("paintpalette", L("自定义颜色"), #selector(customColor))); stack.addArrangedSubview(palette)
        opacitySlider.target = self; opacitySlider.action = #selector(changeOpacity); opacitySlider.isContinuous = true
        opacitySlider.setAccessibilityLabel(L("不透明度")); opacitySlider.widthAnchor.constraint(equalToConstant: 238).isActive = true
        opacityLabel.font = .systemFont(ofSize: 11); stack.addArrangedSubview(opacityLabel); stack.addArrangedSubview(opacitySlider)
        popover.contentViewController = controller; popover.contentSize = NSSize(width: 270,height: 196); popover.behavior = .transient
    }
    func menuWillOpen(_ menu:NSMenu) { contextMenuOpen=true; edgeOutsideSince=nil }
    func menuDidClose(_ menu:NSMenu) { contextMenuOpen=false; edgeOutsideSince=nil }
    @objc func activeSpaceChanged() {
        spaceSettlesUntil=Date().addingTimeInterval(0.5)
        edgeOutsideSince=nil
        if let follower=follower, !follower.suspended { orderOut(nil); follower.hiddenByTarget=true }
        if edgeHidden && note.collapsed != true { edgeTab?.orderFrontRegardless() }
    }
    func windowMenu() -> NSMenuItem {
        let item = NSMenuItem(title: L("便签操作"), action: nil,keyEquivalent: "")
        let menu = NSMenu(); item.submenu = menu
        for (label, action, state) in [
            (L("始终置顶"), #selector(togglePin), note.pinned),
            (L("锁定位置和大小"), #selector(toggleLock), note.locked),
            (L("吸附到顶部"), #selector(dockTop), note.edgeDock == "top"),
            (L("吸附到左侧"), #selector(dockLeft), note.edgeDock == "left"),
            (L("吸附到右侧"), #selector(dockRight), note.edgeDock == "right"),
            (L("取消贴边吸附"), #selector(detachEdge), false),
            (L("绑定窗口…"), #selector(bindWindow), follower?.appMode == false),
            (L("跟随 App…"), #selector(bindApp), follower?.appMode == true),
            (L("取消窗口跟随"), #selector(unbindWindow), false),
            (L("本层最前"), #selector(bringFront), false),
            (L("本层最后"), #selector(sendBack), false),
            (L("快捷键与 Markdown"), #selector(showShortcuts), false),
            (L("删除便签…"), #selector(deleteNote), false)] {
            let entry = NSMenuItem(title: label,action: action,keyEquivalent: ""); entry.target = self; entry.state = state ? .on : .off; menu.addItem(entry)
        }
        menu.addItem(owner.languageMenu())
        return item
    }
    @objc func showShortcuts() {
        let alert = NSAlert(); alert.messageText = L("随手写，用快捷键排版")
        alert.informativeText = L("⌘ + / −：放大 / 缩小字号\n⌘0：恢复默认字号\n⌘1…6：设置当前行标题，重复按取消\n⌘B / ⌘I：粗体 / 斜体\n⌘`：行内代码\n\n也可直接输入 # 标题、## 二级标题，最多六级；**粗体**、*斜体* 和 `代码` 会实时呈现。标记保留，复制后仍是 Markdown。")
        alert.runModal()
    }
    var baseSize: CGFloat { CGFloat(max(11,min(36,note.fontSize ?? 17))) }
    func handleShortcut(_ event: NSEvent) -> Bool {
        let modifiers = event.modifierFlags.intersection(.deviceIndependentFlagsMask)
        guard modifiers.contains(.command), !modifiers.contains(.control), !modifiers.contains(.option), !editor.hasMarkedText() else { return false }
        let key = event.charactersIgnoringModifiers?.lowercased() ?? ""
        if ["+", "=", "-", "0"].contains(key) {
            note.fontSize = key == "0" ? 17 : Double(max(11,min(36,baseSize + (key == "-" ? -1 : 1))))
            renderMarkdown(); owner.changed(); return true
        }
        if let level = Int(key), (1...6).contains(level) { toggleHeading(level); return true }
        if key == "b" || key == "i" || key == "`" { wrapSelection(key == "b" ? "**" : key == "i" ? "*" : "`"); return true }
        return false
    }
    func toggleHeading(_ level: Int) {
        let string = editor.string as NSString
        let selection = editor.selectedRange(); let line = string.lineRange(for: NSRange(location: selection.location,length: 0))
        let content = string.substring(with: line)
        let regex = try! NSRegularExpression(pattern: "^#{1,6}[ \t]+")
        let prefixRange = regex.firstMatch(in: content,range: NSRange(location: 0,length: (content as NSString).length))?.range
        let prefix = String(repeating: "#",count: level) + " "
        let previous = prefixRange.map { (content as NSString).substring(with: $0) } ?? ""
        let replacement = previous == prefix ? "" : prefix
        let range = NSRange(location: line.location,length: prefixRange?.length ?? 0)
        guard editor.shouldChangeText(in: range,replacementString: replacement) else { return }
        editor.textStorage?.replaceCharacters(in: range,with: replacement); editor.didChangeText()
        editor.setSelectedRange(NSRange(location: max(line.location,selection.location + (replacement as NSString).length - range.length),length: 0))
    }
    func wrapSelection(_ marker: String) {
        let selection = editor.selectedRange(); let string = editor.string as NSString
        let content = string.substring(with: selection); let count = (marker as NSString).length
        let previous = selection.location >= count ? string.substring(with: NSRange(location: selection.location-count,length: count)) : ""
        let next = NSMaxRange(selection)+count <= string.length ? string.substring(with: NSRange(location: NSMaxRange(selection),length: count)) : ""
        let unwrap = previous == marker && next == marker
        let range = unwrap ? NSRange(location: selection.location-count,length: selection.length+count*2) : selection
        let replacement = unwrap ? content : marker + content + marker
        guard editor.shouldChangeText(in: range,replacementString: replacement) else { return }
        editor.textStorage?.replaceCharacters(in: range,with: replacement); editor.didChangeText()
        editor.setSelectedRange(NSRange(location: unwrap ? selection.location-count : selection.location+count,length: selection.length))
    }
    func renderMarkdown() {
        guard !editor.hasMarkedText(), let storage = editor.textStorage else { return }
        let string = editor.string; let full = NSRange(location: 0,length: (string as NSString).length)
        let color = currentColor.usingColorSpace(.sRGB) ?? currentColor
        let dark = color.redComponent * 0.2126 + color.greenComponent * 0.7152 + color.blueComponent * 0.0722 < 0.4
        let ink: NSColor = selectedStyle == "pixel" ? NSColor(srgbRed: 0.86,green: 0.87,blue: 1,alpha: 1) : (isMaterial ? NSColor(srgbRed: 0.10,green: 0.23,blue: 0.18,alpha: 1) : (dark ? .white : NSColor(white: 0.2,alpha: 1)))
        func font(_ size: CGFloat,_ weight: NSFont.Weight = .regular) -> NSFont {
            selectedStyle == "pixel" ? .monospacedSystemFont(ofSize: size,weight: weight) : .systemFont(ofSize: size,weight: weight)
        }
        let body = font(baseSize)
        editor.undoManager?.disableUndoRegistration(); storage.beginEditing()
        storage.setAttributes([.font: body,.foregroundColor: ink],range: full)
        let patterns: [(String, NSFont)] = [("(?m)^#{1,6}[ \t]+[^\r\n]*", body), ("\\*\\*[^*\n]+\\*\\*", font(baseSize,.bold)), ("(?<!\\*)\\*[^*\n]+\\*(?!\\*)", NSFontManager.shared.convert(body,toHaveTrait: .italicFontMask)), ("`[^`\n]+`", .monospacedSystemFont(ofSize: baseSize,weight: .medium))]
        for (index, entry) in patterns.enumerated() {
            let regex = try! NSRegularExpression(pattern: entry.0)
            for match in regex.matches(in: string,range: full) {
                if index == 0 {
                    let line = (string as NSString).substring(with: match.range)
                    let level = line.prefix(while: { $0 == "#" }).count
                    let scale: [CGFloat] = [1.8,1.5,1.3,1.18,1.08,1]
                    storage.addAttribute(.font,value: font(baseSize * scale[level-1],.semibold),range: match.range)
                    storage.addAttribute(.foregroundColor,value: ink.withAlphaComponent(0.45),range: NSRange(location: match.range.location,length: level))
                } else { storage.addAttribute(.font,value: entry.1,range: match.range) }
            }
        }
        if selectedStyle == "pixel" {
            let shadow = NSShadow(); shadow.shadowColor = NSColor.black; shadow.shadowBlurRadius = 4; shadow.shadowOffset = .zero
            storage.addAttribute(.shadow,value: shadow,range: full)
        }
        storage.endEditing(); editor.undoManager?.enableUndoRegistration()
        editor.typingAttributes = [.font: body,.foregroundColor: ink]
    }
    func snapshot() -> Note {
        note.text = editor.string
        var stableFrame=frame
        if let origin=motionOrigin { stableFrame.origin=origin }
        let rect = contentRect(forFrameRect: stableFrame)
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
        let color = currentColor; isOpaque = !isMaterial; backgroundColor = isMaterial ? .clear : color; editor.backgroundColor = color; editor.enclosingScrollView?.backgroundColor = color
        editor.drawsBackground = !["pixel", "engraving", "rain", "bubble"].contains(selectedStyle)
        editor.enclosingScrollView?.drawsBackground = !["pixel", "engraving", "rain", "bubble"].contains(selectedStyle)
        let shadow = NSShadow(); shadow.shadowColor = NSColor.black; shadow.shadowBlurRadius = 4; shadow.shadowOffset = .zero
        if selectedStyle == "pixel" {
            editor.typingAttributes[.shadow] = shadow
            editor.textStorage?.addAttribute(.shadow, value: shadow, range: NSRange(location: 0,length: editor.string.utf16.count))
        } else {
            editor.typingAttributes.removeValue(forKey: .shadow)
            editor.textStorage?.removeAttribute(.shadow, range: NSRange(location: 0,length: editor.string.utf16.count))
        }
        let rgb = color.usingColorSpace(.sRGB) ?? color
        let dark = (rgb.redComponent * 0.2126 + rgb.greenComponent * 0.7152 + rgb.blueComponent * 0.0722) < 0.4
        let ink: NSColor = selectedStyle == "pixel" ? NSColor(srgbRed: 0.72, green: 0.74, blue: 1, alpha: 1) : (isMaterial ? NSColor(srgbRed: 0.10,green: 0.23,blue: 0.18,alpha: 1) : (dark ? .white : NSColor(white: 0.2, alpha: 1)))
        editor.font = selectedStyle == "pixel" ? .monospacedSystemFont(ofSize: baseSize, weight: .regular) : .systemFont(ofSize: baseSize)
        if let surface = contentView as? NoteSurface { surface.materialStyle = selectedStyle; surface.frostColor = currentFrostColor; surface.pixel = selectedStyle == "pixel"; surface.dotColor = currentDotColor; surface.needsDisplay = true }
        styleSelect.selectItem(at: ["classic", "pixel", "engraving", "rain", "bubble"].firstIndex(of: selectedStyle) ?? 0)
        editor.textColor = ink; editor.insertionPointColor = ink; footer.textColor = ink.withAlphaComponent(0.65)
        contentView?.subviews.compactMap { $0 as? NSStackView }.forEach { row in row.arrangedSubviews.compactMap { $0 as? NSButton }.forEach { $0.contentTintColor = ink; if let button = $0 as? MaterialButton { button.materialStyle = selectedStyle; button.pigment = currentFrostColor; button.needsDisplay = true } } }
        pinButton.image = NSImage(systemSymbolName:note.pinned ? "pin.fill" : "pin.slash",accessibilityDescription:note.pinned ? L("取消置顶") : L("始终置顶"))
        pinButton.toolTip = note.pinned ? L("已置顶 · 点击取消") : L("未置顶 · 点击置顶")
        pinButton.setAccessibilityLabel(note.pinned ? L("取消置顶") : L("始终置顶"))
        pinButton.setAccessibilityValue(note.pinned ? L("已置顶") : L("未置顶"))
        level = note.pinned ? .floating : .normal; alphaValue = max(0.3, min(1, note.opacity ?? 1))
        isMovable = false
        if note.locked { styleMask.remove(.resizable) } else { styleMask.insert(.resizable) }
        title = note.locked ? L("Sticky · 已锁定") : "Sticky"
        opacityLabel.stringValue = L("不透明度") + "  \(Int(alphaValue * 100))%"
        opacitySlider.doubleValue = alphaValue * 100
        renderMarkdown()
        paletteLabel.isHidden = false; paletteRow?.isHidden = false
        popover.contentSize = NSSize(width: 270,height: 196)
        paletteLabel.stringValue = selectedStyle == "pixel" ? L("点阵颜色") : isMaterial ? L("材质颜色") : L("便签颜色")
        for (index, dot) in dots.enumerated() {
            let pixel = selectedStyle == "pixel"
            dot.swatch = pixel ? dotColors[index] : isMaterial ? frostColors[index] : colors[index]
            let label = pixel ? dotColorNames[index] : isMaterial ? frostColorNames[index] : [L("暖黄"), L("护眼绿"), L("浅蓝"), L("淡粉"), L("浅紫"), L("纸白")][index]
            dot.toolTip = label; dot.setAccessibilityLabel(label)
            dot.selected = pixel ? currentDotColor.isEqual(dotColors[index]) : isMaterial ? currentFrostColor.isEqual(frostColors[index]) : (note.customColor == nil && index == note.color)
            dot.needsDisplay = true
        }
        bubble?.level = note.pinned ? .floating : .normal
        bubble?.contentView?.needsDisplay = true
    }
    func showSavedState() { if note.collapsed == true { collapse() } else { makeKeyAndOrderFront(nil); if note.edgeDock != nil { startEdgeDock() } } }
    func hideNote() { follower?.suspended=true; stopEdgeDock(); popover.close(); bubble?.orderOut(nil); orderOut(nil) }
    @objc func expand() {
        follower?.suspended=false;
        bubble?.orderOut(nil); note.collapsed = false; edgeHidden=false; edgeTab?.orderOut(nil); keepOnScreen(); makeKeyAndOrderFront(nil); if note.edgeDock != nil { startEdgeDock() }; owner.changed()
    }
    @objc func collapse() {
        follower?.suspended=true;
        stopEdgeDock(); popover.close(); note.collapsed = true
        if bubble == nil { bubble = BubbleWindow(noteWindow: self) }
        bubble?.keepOnScreen(); bubble?.orderFrontRegardless(); orderOut(nil); owner.changed()
    }
    @objc func closeNote() { hideNote(); owner.changed(); _ = owner.save() }
    @objc func deleteNote() { popover.close(); owner.remove(self) }
    @objc func addNote() { owner.newNote() }
    @objc func togglePin() { note.pinned.toggle(); refresh(); owner.changed() }
    @objc func toggleLock() { note.locked.toggle(); refresh(); owner.changed() }
    @objc func openSettings() { if popover.isShown { popover.close() } else { popover.show(relativeTo: settings.bounds, of: settings, preferredEdge: .maxY) } }
    @objc func changeStyle() { note.style = ["classic", "pixel", "engraving", "rain", "bubble"][styleSelect.indexOfSelectedItem]; refresh(); owner.changed() }
    @objc func pickColor(_ sender: NSButton) {
        if selectedStyle == "pixel", let color = dotColors[sender.tag].usingColorSpace(.sRGB) {
            note.dotColor = [color.redComponent,color.greenComponent,color.blueComponent]
        } else if isMaterial, let color = frostColors[sender.tag].usingColorSpace(.sRGB) {
            note.frostColor = [color.redComponent,color.greenComponent,color.blueComponent]
        } else { note.style = "classic"; note.color = sender.tag; note.customColor = nil }
        refresh(); owner.changed()
    }
    @objc func customColor() {
        let panel = NSColorPanel.shared; panel.color = selectedStyle == "pixel" ? currentDotColor : isMaterial ? currentFrostColor : currentColor; panel.showsAlpha = false
        panel.setTarget(self); panel.setAction(#selector(colorChanged(_:))); panel.isContinuous = true
        popover.close(); panel.orderFront(nil)
    }
    @objc func colorChanged(_ sender: NSColorPanel) {
        guard let color = sender.color.usingColorSpace(.sRGB) else { return }
        if selectedStyle == "pixel" { note.dotColor = [color.redComponent,color.greenComponent,color.blueComponent] }
        else if isMaterial { note.frostColor = [color.redComponent,color.greenComponent,color.blueComponent] }
        else { note.style = "classic"; note.customColor = [color.redComponent,color.greenComponent,color.blueComponent] }
        refresh(); owner.changed()
    }
    @objc func changeOpacity() { note.opacity = opacitySlider.doubleValue / 100; refresh(); owner.changed() }
    @objc func bringFront() { popover.close(); orderFrontRegardless() }
    @objc func sendBack() { popover.close(); orderBack(nil) }
    func textDidChange(_ notification: Notification) { dockEditing=true; renderMarkdown(); owner.changed() }
    func windowDidMove(_ notification: Notification) {
        if !edgeApplying && NSEvent.pressedMouseButtons != 0 { edgeDragPending=true; ensureEdgeTimer() }
        owner.changed()
    }
    func windowDidResize(_ notification: Notification) { if !edgeApplying && note.edgeDock != nil { positionEdge() }; owner.changed() }
    func windowDidResignKey(_ notification: Notification) { dockEditing=false; level=note.pinned ? .floating:.normal; _ = owner.save() }
    deinit { NSWorkspace.shared.notificationCenter.removeObserver(self); fadeTimer?.invalidate(); follower?.stop(); edgeTimer?.invalidate(); NotificationCenter.default.removeObserver(self) }
    static func nearestEdge(_ rect:NSRect,in area:NSRect) -> String? {
        let candidates:[(String,CGFloat)]=[("top",abs(area.maxY-rect.maxY)),("left",abs(area.minX-rect.minX)),("right",abs(area.maxX-rect.maxX))]
        return candidates.filter { $0.1 <= 18 }.min(by:{ $0.1 < $1.1 })?.0
    }
    var edgeArea:NSRect { (NSScreen.screens.max(by:{ $0.visibleFrame.intersection(frame).area < $1.visibleFrame.intersection(frame).area }) ?? NSScreen.main)?.visibleFrame ?? frame }
    func ensureEdgeTimer() {
        if edgeTimer == nil { edgeTimer=Timer.scheduledTimer(withTimeInterval:0.12,repeats:true) { [weak self] _ in self?.edgeTick() } }
    }
    func finishEdgeDrag() {
        guard !note.locked else { return }
        if let follower=follower { follower.updateOffset(); return }
        edgeDragPending=false; dockEditing=false
        note.edgeDock=Self.nearestEdge(frame,in:edgeArea)
        if note.edgeDock != nil { startEdgeDock() } else { stopEdgeDock(); level=note.pinned ? .floating:.normal }
        owner.changed()
    }
    func positionEdge() {
        guard let edge=note.edgeDock, !edgeApplying else { return }
        edgeApplying=true; defer { edgeApplying=false }
        let area=edgeArea; var r=frame
        r.size.width=min(r.width,area.width); r.size.height=min(r.height,area.height)
        r.origin.x=max(area.minX,min(r.minX,area.maxX-r.width)); r.origin.y=max(area.minY,min(r.minY,area.maxY-r.height))
        if edge=="top" { r.origin.y=area.maxY-r.height } else if edge=="left" { r.origin.x=area.minX } else { r.origin.x=area.maxX-r.width }
        setFrame(r,display:true)
        if edgeTab == nil { edgeTab=EdgeTabWindow(note:self) }
        let tab:NSRect
        if edge=="top" { tab=NSRect(x:r.midX-24,y:area.maxY-9,width:48,height:9) }
        else { tab=NSRect(x:edge=="left" ? area.minX:area.maxX-9,y:r.midY-24,width:9,height:48) }
        edgeTab?.setFrame(tab,display:true)
    }
    func startEdgeDock() { cancelFade(); positionEdge(); if isVisible { fade(show:true,docking:true) }; edgeOutsideSince=nil; ensureEdgeTimer() }
    func stopEdgeDock() { cancelFade(); edgeTimer?.invalidate(); edgeTimer=nil; edgeTab?.orderOut(nil); edgeHidden=false; edgeOutsideSince=nil; edgeDragPending=false }
    func edgeTick(now:Date=Date(),point:NSPoint=NSEvent.mouseLocation,buttons:Int=Int(NSEvent.pressedMouseButtons)) {
        if edgeDragPending { if buttons==0 { finishEdgeDrag() }; return }
        guard note.edgeDock != nil, note.collapsed != true, !fading, !contextMenuOpen, Date()>=spaceSettlesUntil else { return }
        if edgeHidden {
            if edgeTab?.isVisible == true && edgeTab!.frame.contains(point) { revealEdge() }
            return
        }
        guard isVisible else { return }
        if frame.contains(point) || buttons != 0 || (dockEditing && isKeyWindow) || editor.hasMarkedText() || popover.isShown || NSColorPanel.shared.isVisible {
            edgeOutsideSince=nil; return
        }
        if edgeOutsideSince == nil { edgeOutsideSince=now }
        if now.timeIntervalSince(edgeOutsideSince!) >= 0.65 { tuckEdge() }
    }
    func tuckEdge() {
        guard note.edgeDock != nil else { return }
        positionEdge(); edgeHidden=true; edgeOutsideSince=nil
        fade(show:false) { [weak self] in self?.orderOut(nil); self?.edgeTab?.orderFrontRegardless() }
    }
    func revealEdge() {
        edgeHidden=false; edgeTab?.orderOut(nil); level = .floating; fade(show:true); edgeOutsideSince=nil; dockEditing=false
    }
    var motionOrigin:NSPoint?
    func motionMove(_ point:NSPoint) { edgeApplying=true; setFrameOrigin(point); edgeApplying=false }
    func cancelFade() {
        fadeTimer?.invalidate(); fadeTimer=nil
        fadeGeneration += 1; fading=false
        if let origin=motionOrigin { motionMove(origin); motionOrigin=nil }
        alphaValue=max(0.3,min(1,note.opacity ?? 1))
    }
    // Damped spring for attachment; complete travel for hiding, no initial opacity flash.
    static func springOffset(_ t:Double)->Double { t>=1 ? 0:exp(-7*t)*cos(10*t) }
    func fade(show:Bool, docking:Bool=false, completion:(()->Void)?=nil) {
        cancelFade()
        let opacity=max(0.3,min(1,note.opacity ?? 1))
        guard motionEnabled, !NSWorkspace.shared.accessibilityDisplayShouldReduceMotion else {
            if show { orderFrontRegardless() }; completion?(); return
        }
        let generation=fadeGeneration; fading=true
        let origin=frame.origin; motionOrigin=origin
        let distance:CGFloat = docking ? -18 : (note.edgeDock == "top" ? frame.height:frame.width)+12
        let dx:CGFloat = note.edgeDock == "left" ? -distance : note.edgeDock == "right" ? distance : 0
        let dy:CGFloat = note.edgeDock == "top" ? distance : 0
        if show { motionMove(NSPoint(x:origin.x+dx,y:origin.y+dy)); orderFrontRegardless() }
        let started=ProcessInfo.processInfo.systemUptime
        let timer=Timer(timeInterval:0.016,repeats:true) { [weak self] timer in
            guard let self=self, self.fadeGeneration==generation else { timer.invalidate(); return }
            let t=min(1,(ProcessInfo.processInfo.systemUptime-started)/(show ? (docking ? 0.46:0.30):0.36))
            // Limit rebound to twelve points, even with very large notes.
            let progress:Double = show ? (docking ? max(-12/max(1,abs(Double(distance))),Self.springOffset(t)) : pow(1-t,3)) : t*t*(3-2*t)
            self.motionMove(NSPoint(x:origin.x+dx*progress,y:origin.y+dy*progress))
            self.alphaValue=opacity
            if t>=1 {
                timer.invalidate(); self.fadeTimer=nil; self.fading=false
                completion?(); self.motionMove(origin); self.motionOrigin=nil; self.alphaValue=opacity
            }
        }
        fadeTimer=timer; RunLoop.main.add(timer,forMode:.common)
    }

    @objc func bindWindow() { beginFollow(appMode:false) }
    @objc func bindApp() { beginFollow(appMode:true) }
    static var lastPermissionNotice=Date.distantPast
    func beginFollow(appMode:Bool) {
        guard !note.locked else { return }
        guard AXIsProcessTrusted() else {
            footer.stringValue=L("辅助功能权限尚未生效")
            guard Date().timeIntervalSince(Self.lastPermissionNotice)>60 else { return }
            Self.lastPermissionNotice=Date()
            let alert=NSAlert(); alert.messageText=L("辅助功能权限尚未生效")
            alert.informativeText=L("如果已经开启，可能授权的是更新前的 Sticky。请在辅助功能列表移除旧条目，再添加下面这份应用并开启权限，然后退出并重新打开 Sticky。")+"\n\n"+Bundle.main.bundlePath
            alert.addButton(withTitle:L("打开系统设置")); alert.addButton(withTitle:L("取消"))
            if alert.runModal() == .alertFirstButtonReturn { NSWorkspace.shared.open(URL(string:"x-apple.systempreferences:com.apple.preference.security?Privacy_Accessibility")!) }
            return
        }
        var candidates:[(NSRunningApplication,AXUIElement,String)]=[]
        for app in NSWorkspace.shared.runningApplications.sorted(by:{ ($0.localizedName ?? "") < ($1.localizedName ?? "") }) where app.activationPolicy == .regular && app.processIdentifier != ProcessInfo.processInfo.processIdentifier {
            let element=AXUIElementCreateApplication(app.processIdentifier); AXUIElementSetMessagingTimeout(element,0.15)
            let windows=WindowFollower.attribute(element,kAXWindowsAttribute) as? [AXUIElement] ?? []
            for (index,window) in windows.enumerated() {
                AXUIElementSetMessagingTimeout(window,0.15)
                guard WindowFollower.rect(window) != nil, (WindowFollower.attribute(window,kAXMinimizedAttribute) as? Bool) != true else { continue }
                let title=WindowFollower.attribute(window,kAXTitleAttribute) as? String ?? ""
                let label=(app.localizedName ?? "App")+" — "+(title.isEmpty ? L("窗口")+" \(index+1)":title)
                candidates.append((app,window,label))
                if appMode { break }
            }
        }
        let alert=NSAlert(); alert.messageText=appMode ? L("选择要跟随的 App"):L("选择要绑定的窗口")
        guard !candidates.isEmpty else {
            alert.informativeText=L("没有读取到可用窗口。请打开一个普通窗口；如果已经打开，请检查权限是否授予了当前这份 Sticky。无需全屏。")
            alert.addButton(withTitle:L("取消")); alert.runModal(); return
        }
        let picker=NSPopUpButton(frame:NSRect(x:0,y:0,width:440,height:28))
        for item in candidates { picker.addItem(withTitle:appMode ? (item.0.localizedName ?? "App"):item.2) }
        alert.accessoryView=picker; alert.addButton(withTitle:L("绑定")); alert.addButton(withTitle:L("取消"))
        guard alert.runModal() == .alertFirstButtonReturn else { return }
        let selected=candidates[picker.indexOfSelectedItem]
        unbindWindow(); detachEdge()
        let follow=WindowFollower(note:self,appMode:appMode); follow.app=selected.0; follow.target=selected.1; follow.offset=NSPoint(x:-12,y:-12)
        follower=follow; follow.updateStatus(); follow.start()
        selected.0.activate(options:[])
        if !appMode { AXUIElementPerformAction(selected.1,kAXRaiseAction as CFString) }
    }
    @objc func unbindWindow() {
        let wasHidden=follower?.hiddenByTarget == true
        follower?.stop(); follower=nil; footer.stringValue=L("自动保存")
        level=note.pinned ? .floating:.normal
        if wasHidden { orderFrontRegardless() }
    }
    func dock(to edge:String) {
        guard !note.locked, ["top","left","right"].contains(edge) else { return }
        unbindWindow(); note.edgeDock=edge; dockEditing=false; startEdgeDock(); owner.changed()
    }
    @objc func dockTop() { dock(to:"top") }
    @objc func dockLeft() { dock(to:"left") }
    @objc func dockRight() { dock(to:"right") }
    @objc func detachEdge() {
        let wasHidden=edgeHidden; note.edgeDock=nil; stopEdgeDock(); level=note.pinned ? .floating:.normal
        if wasHidden { makeKeyAndOrderFront(nil) }; owner.changed()
    }
    @objc func edgeScreenChanged() { if note.edgeDock != nil { positionEdge() } else { keepOnScreen() } }
    func windowShouldClose(_ sender: NSWindow) -> Bool { closeNote(); return false }
}

final class WindowFollower {
    weak var note:NoteWindow?
    let appMode:Bool
    var timer:Timer?
    var target:AXUIElement?
    var app:NSRunningApplication?
    var offset=NSPoint.zero
    var suspended=false
    var hiddenByTarget=false
    var readFailures=0
    var deadline=Date().addingTimeInterval(10)
    init(note:NoteWindow,appMode:Bool) { self.note=note; self.appMode=appMode }
    func start() { timer=Timer.scheduledTimer(withTimeInterval:0.12,repeats:true) { [weak self] _ in self?.tick() } }
    func stop() { timer?.invalidate(); timer=nil }
    static func attribute(_ element:AXUIElement,_ key:String)->CFTypeRef? {
        var value:CFTypeRef?
        return AXUIElementCopyAttributeValue(element,key as CFString,&value) == .success ? value:nil
    }
    static func focused(_ app:NSRunningApplication)->AXUIElement? {
        let element=AXUIElementCreateApplication(app.processIdentifier)
        AXUIElementSetMessagingTimeout(element,0.15)
        guard let value=attribute(element,kAXFocusedWindowAttribute), CFGetTypeID(value)==AXUIElementGetTypeID() else { return nil }
        let window=unsafeBitCast(value,to:AXUIElement.self)
        AXUIElementSetMessagingTimeout(window,0.15)
        return window
    }
    static func rect(_ element:AXUIElement)->NSRect? {
        guard let p=attribute(element,kAXPositionAttribute), CFGetTypeID(p)==AXValueGetTypeID(),
              let s=attribute(element,kAXSizeAttribute), CFGetTypeID(s)==AXValueGetTypeID() else { return nil }
        var point=CGPoint.zero; var size=CGSize.zero
        guard AXValueGetValue(unsafeBitCast(p,to:AXValue.self),.cgPoint,&point), AXValueGetValue(unsafeBitCast(s,to:AXValue.self),.cgSize,&size), size.width>0, size.height>0 else { return nil }
        return cocoaRect(position:point,size:size,desktopTop:NSScreen.screens.first?.frame.maxY ?? 0)
    }
    static func cocoaRect(position:CGPoint,size:CGSize,desktopTop:CGFloat)->NSRect {
        NSRect(x:position.x,y:desktopTop-position.y-size.height,width:size.width,height:size.height)
    }
    func updateStatus() {
        guard let note=note, let app=app else { return }
        let title=target.flatMap { Self.attribute($0,kAXTitleAttribute) as? String } ?? ""
        let text=(appMode ? L("跟随 App："):L("绑定窗口："))+(app.localizedName ?? "App")+(title.isEmpty ? "":" · "+title)
        note.footer.stringValue=text; note.footer.toolTip=text
    }
    func updateOffset() {
        guard let note=note, let target=target, let rect=Self.rect(target) else { return }
        offset=NSPoint(x:note.frame.maxX-rect.maxX,y:note.frame.maxY-rect.maxY)
    }
    func tick() {
        guard let note=note else { stop(); return }
        if suspended || note.contextMenuOpen || Date()<note.spaceSettlesUntil { return }
        guard AXIsProcessTrusted() else { note.unbindWindow(); note.footer.stringValue=L("辅助功能权限尚未生效"); return }
        if app==nil {
            guard Date()<deadline else { note.unbindWindow(); note.footer.stringValue=L("未选择目标，请重试"); return }
            guard let front=NSWorkspace.shared.frontmostApplication, front.processIdentifier != ProcessInfo.processInfo.processIdentifier,
                  front.activationPolicy == .regular, let window=Self.focused(front), Self.rect(window) != nil else { return }
            app=front; target=window
            offset=NSPoint(x:-12,y:-12)
            note.footer.stringValue=L("跟随：")+(front.localizedName ?? "App")
        }
        guard let app=app, !app.isTerminated else { note.unbindWindow(); return }
        if appMode, let window=Self.focused(app) { target=window }
        updateStatus()
        guard let target=target else { return }
        let front=NSWorkspace.shared.frontmostApplication?.processIdentifier
        let focused=Self.focused(app)
        let differentWindow = !appMode && front==app.processIdentifier && (focused == nil || !CFEqual(focused!,target))
        if differentWindow || app.isHidden || (front != app.processIdentifier && front != ProcessInfo.processInfo.processIdentifier) || (Self.attribute(target,kAXMinimizedAttribute) as? Bool)==true {
            note.orderOut(nil); hiddenByTarget=true; return
        }
        guard let rect=Self.rect(target) else {
            // A closed window is no longer an element. Temporary AX failures merely hide.
            var value:CFTypeRef?
            let error=AXUIElementCopyAttributeValue(target,kAXRoleAttribute as CFString,&value)
            readFailures += 1
            if !appMode && (error == .invalidUIElement || readFailures>=20) { note.unbindWindow(); return }
            note.orderOut(nil); hiddenByTarget=true; return
        }
        readFailures=0
        // AX focused windows can remain stale after a Space switch. Check visible geometry.
        if let windows=CGWindowListCopyWindowInfo([.optionOnScreenOnly,.excludeDesktopElements],kCGNullWindowID) as? [[String:Any]] {
            let visible=windows.contains { info in
                guard (info[kCGWindowOwnerPID as String] as? Int)==Int(app.processIdentifier),
                      (info[kCGWindowLayer as String] as? Int)==0,
                      let bounds=info[kCGWindowBounds as String] as? NSDictionary,
                      let cg=CGRect(dictionaryRepresentation:bounds) else { return false }
                let r=Self.cocoaRect(position:cg.origin,size:cg.size,desktopTop:NSScreen.screens.first?.frame.maxY ?? 0)
                return r.intersection(rect).area / max(1,max(r.area,rect.area)) > 0.85
            }
            if !visible { note.orderOut(nil); hiddenByTarget=true; return }
        }
        if !note.manualDragging {
            note.edgeApplying=true
            let origin=NSPoint(x:rect.maxX+offset.x-note.frame.width,y:rect.maxY+offset.y-note.frame.height)
            if note.frame.origin != origin { note.setFrameOrigin(origin) }
            note.edgeApplying=false
        }
        note.level = .floating
        if hiddenByTarget { note.orderFrontRegardless(); hiddenByTarget=false }
    }
}

private extension NSRect { var area:CGFloat { isNull ? 0:width*height } }
final class EdgeTabWindow:NSPanel {
    init(note:NoteWindow) {
        super.init(contentRect:.zero,styleMask:[.borderless,.nonactivatingPanel],backing:.buffered,defer:false)
        isOpaque=false; backgroundColor = .clear; level = .floating; hasShadow=false; isReleasedWhenClosed=false; hidesOnDeactivate=false
        collectionBehavior=[.canJoinAllSpaces,.fullScreenAuxiliary]
        let view=EdgeTabView(); view.note=note; contentView=view
        view.toolTip=L("悬停展开 Sticky · 右键取消吸附"); view.setAccessibilityElement(true); view.setAccessibilityRole(.button); view.setAccessibilityLabel(L("展开贴边便签"))
    }
}
final class EdgeTabView:NSView {
    weak var note:NoteWindow?
    override func draw(_ rect:NSRect) { NSColor(srgbRed:0.11,green:0.23,blue:0.21,alpha:0.92).setFill(); NSBezierPath(roundedRect:bounds,xRadius:4,yRadius:4).fill() }
    override func mouseDown(with event:NSEvent) { note?.revealEdge(); note?.makeKeyAndOrderFront(nil) }
    override func rightMouseDown(with event:NSEvent) {
        let menu=NSMenu(); let item=NSMenuItem(title:L("取消贴边吸附"),action:#selector(NoteWindow.detachEdge),keyEquivalent:""); item.target=note; menu.addItem(item); NSMenu.popUpContextMenu(menu,with:event,for:self)
    }
    override func accessibilityPerformPress() -> Bool { note?.revealEdge(); return true }
}

final class BubbleWindow: NSPanel {
    unowned let noteWindow: NoteWindow
    init(noteWindow: NoteWindow) {
        self.noteWindow = noteWindow
        let origin = NSPoint(x: noteWindow.note.ballX ?? noteWindow.frame.maxX - 60, y: noteWindow.note.ballY ?? noteWindow.frame.maxY - 60)
        super.init(contentRect: NSRect(origin: origin, size: NSSize(width: 48, height: 48)), styleMask: [.borderless, .nonactivatingPanel], backing: .buffered, defer: false)
        isOpaque = false; backgroundColor = .clear; hasShadow = true; level = noteWindow.note.pinned ? .floating : .normal; isReleasedWhenClosed = false
        hidesOnDeactivate = false; collectionBehavior = [.canJoinAllSpaces, .fullScreenAuxiliary, .fullScreenDisallowsTiling]
        let view = BubbleView(); view.noteWindow = noteWindow; contentView = view
        view.toolTip = L("单击展开 · 拖动移动 · 右键关闭")
        view.setAccessibilityElement(true); view.setAccessibilityRole(.button); view.setAccessibilityLabel(L("展开Sticky"))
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
        StickyLogo.draw(in:bounds.insetBy(dx:3,dy:3))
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
        for (title, action) in [(L("展开便签"), #selector(NoteWindow.expand)), (L("关闭（保留内容）"), #selector(NoteWindow.closeNote)), (L("删除便签…"), #selector(NoteWindow.deleteNote))] {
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
