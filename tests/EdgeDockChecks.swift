_ = NSApplication.shared
let area=NSRect(x:-1440,y:40,width:1440,height:860)
assert(NoteWindow.nearestEdge(NSRect(x:-1100,y:580,width:340,height:320),in:area)=="top")
assert(NoteWindow.nearestEdge(NSRect(x:-1432,y:180,width:340,height:320),in:area)=="left")
assert(NoteWindow.nearestEdge(NSRect(x:-340,y:180,width:340,height:320),in:area)=="right")
assert(NoteWindow.nearestEdge(NSRect(x:-900,y:300,width:340,height:320),in:area)==nil)
let legacy=try JSONDecoder().decode(Note.self,from:JSONEncoder().encode(Note()))
assert(legacy.edgeDock==nil)
let owner=NotesApp()
var data=Note(); data.text="# 保留原文"; data.edgeDock="top"; data.pinned=false
let window=NoteWindow(owner:owner,note:data)
window.showSavedState(); owner.pending?.cancel()
let original=window.frame
assert(abs(window.frame.maxY-window.edgeArea.maxY)<1)
let outside=NSPoint(x:window.frame.midX,y:window.frame.minY-80)
let now=Date()
window.edgeTick(now:now,point:outside,buttons:0)
assert(!window.edgeHidden)
window.edgeTick(now:now.addingTimeInterval(0.7),point:outside,buttons:0)
assert(window.edgeHidden && !window.isVisible && window.edgeTab!.isVisible)
let saved=window.snapshot()
assert(saved.width>=300 && saved.height>=220 && saved.text==data.text && saved.edgeDock=="top")
window.edgeTick(point:NSPoint(x:window.edgeTab!.frame.midX,y:window.edgeTab!.frame.midY),buttons:0)
assert(!window.edgeHidden && window.isVisible && !window.edgeTab!.isVisible)
window.edgeTick(now:now,point:outside,buttons:1)
window.edgeTick(now:now.addingTimeInterval(2),point:outside,buttons:1)
assert(!window.edgeHidden)
window.hideNote(); assert(window.edgeTimer==nil && !window.edgeTab!.isVisible)
window.expand(); owner.pending?.cancel(); assert(window.edgeTimer != nil)
window.detachEdge(); owner.pending?.cancel(); assert(window.note.edgeDock==nil && window.edgeTimer==nil && window.level == .normal)
window.note.locked=true; window.dockTop(); assert(window.note.edgeDock==nil)
window.note.locked=false
window.note.edgeDock="left"; window.startEdgeDock(); assert(abs(window.frame.minX-window.edgeArea.minX)<1)
window.note.edgeDock="right"; window.positionEdge(); assert(abs(window.frame.maxX-window.edgeArea.maxX)<1)
window.collapse(); owner.pending?.cancel(); assert(window.edgeTimer==nil && !window.edgeTab!.isVisible)
window.hideNote(); owner.pending?.cancel()
print("PASS: top/left/right and negative-screen geometry; hover reveal; delayed hide; mouse drag guard; unchanged text and dimensions; close/show; detach; lock; bubble mode")

// Waking an unpinned note temporarily floats it without changing persisted pin state.
owner.notes=[window]
window.note.locked=false; window.note.pinned=false
let wakeSize=window.frame.size
owner.showAll(); owner.pending?.cancel()
assert(window.isVisible && window.level == .floating && !window.note.pinned)
assert(window.frame.size==wakeSize)
window.windowDidResignKey(Notification(name:NSWindow.didResignKeyNotification))
assert(window.level == .normal)
assert(!window.isMovable && !window.isMovableByWindowBackground)
assert(window.collectionBehavior.contains(.fullScreenAuxiliary))
assert(window.collectionBehavior.contains(.fullScreenDisallowsTiling))
assert(Loc.english["吸附到顶部"] == "Dock to top")
assert(Loc.english["撤销"] == "Undo")
// Register a non-default combination so the running app keeps its normal shortcut.
assert(owner.registerHotKey(keyCode:UInt32(kVK_F18),modifiers:UInt32(cmdKey | controlKey | optionKey | shiftKey))==noErr)
window.hideNote()
var hotEvent:EventRef?
assert(CreateEvent(nil,OSType(kEventClassKeyboard),UInt32(kEventHotKeyPressed),0,0,&hotEvent)==noErr)
var hotID=EventHotKeyID(signature:0x53544B59,id:1)
assert(SetEventParameter(hotEvent!,EventParamName(kEventParamDirectObject),EventParamType(typeEventHotKeyID),MemoryLayout<EventHotKeyID>.size,&hotID)==noErr)
assert(SendEventToEventTarget(hotEvent!,GetApplicationEventTarget())==noErr)
ReleaseEvent(hotEvent!)
assert(window.isVisible)
owner.applicationWillTerminate(Notification(name:NSApplication.willTerminateNotification))
window.hideNote(); owner.pending?.cancel()
print("PASS: wake preserves size and pin preference; no system title drag; fullscreen panel flags; translations; hotkey registration, dispatch and cleanup")

for edge in ["left","right"] {
    window.note.locked=false; window.expand(); window.dock(to:edge)
    let size=window.frame.size
    assert(window.note.edgeDock==edge)
    let r=window.edgeTab!.frame
    assert(r.width==9 && r.height==48)
    assert(abs((edge=="left" ? r.minX:r.maxX)-(edge=="left" ? window.edgeArea.minX:window.edgeArea.maxX))<1)
    window.tuckEdge(); assert(window.edgeHidden && window.edgeTab!.isVisible)
    window.edgeTick(point:NSPoint(x:r.midX,y:r.midY),buttons:0)
    assert(window.isVisible && !window.edgeHidden && window.frame.size==size)
    let restored=try JSONDecoder().decode(Note.self,from:JSONEncoder().encode(window.snapshot()))
    assert(restored.edgeDock==edge && restored.text==data.text)
    window.note.locked=true; window.dock(to:edge=="left" ? "right":"left"); assert(window.note.edgeDock==edge)
    window.note.locked=false; window.detachEdge(); assert(window.note.edgeDock==nil)
}
window.hideNote(); owner.pending?.cancel()
print("PASS: left/right menu docking, side handle geometry, hover reveal, persistence, size preservation and lock")
