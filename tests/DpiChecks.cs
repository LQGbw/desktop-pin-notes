using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
using System.IO;
class DpiChecks {
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 static object Field(object o,string n) { return o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o); }
 static void Check(bool ok,string name) { if(!ok) throw new Exception(name); }
 [STAThread] static void Main() { try { Run(); } catch(Exception e) { Console.WriteLine("FAIL: "+e.Message); Environment.ExitCode=1; } }
 static void Run() {
  DpiWindow.EnableAwareness(); Application.EnableVisualStyles();
  Environment.SetEnvironmentVariable("STICKY_DATA_DIRECTORY",Path.GetFullPath("dist/dpi-test-"+Guid.NewGuid().ToString("N")));
  var app=new NotesApp(false);
  try {
   var note=app.Windows[0]; note.DetachEdge(); note.ApplyWindowDpi(96,null);
   var second=new NoteWindow(app,new NoteData()); var other=second.Size; float otherScale=second.WindowScale;
   var editor=(RichTextBox)Field(note,"editor"); editor.Text="日本語 한국어 中文 **bold**"; editor.Select(2,3);
   var header=(Control)Field(note,"header"); int header96=header.Height; float font96=editor.Font.Size;
   var status=(Control)Field(note,"status"); float status96=status.Font.Size;
   var panel=((ToolStripControlHost)((ContextMenuStrip)Field(note,"appearanceMenu")).Items[0]).Control;
   for(int cycle=0;cycle<8;cycle++) foreach(int dpi in new[]{144,192,96}) {
    int[] rect={100,100,100+420*dpi/96,100+420*dpi/96}; IntPtr memory=Marshal.AllocHGlobal(16);
    try { Marshal.Copy(rect,0,memory,4); SendMessage(note.Handle,0x2E0,(IntPtr)((dpi<<16)|dpi),memory); } finally { Marshal.FreeHGlobal(memory); }
    Check(Math.Abs(note.WindowScale-dpi/96F)<.001,"DPI state");
    Check(note.Width==420*dpi/96,"Suggested width");
    Check(Math.Abs(header.Height-header96*dpi/96.0)<=1,"Toolbar scaling");
    Check(Math.Abs(editor.Font.Size-font96*dpi/96.0)<.1,"Editor font scaling");
    Check(Math.Abs(status.Font.Size-status96*dpi/96.0)<.1,"Status font scaling");
    Check(Math.Abs(panel.Width-264*dpi/96.0)<=1,"Appearance scaling");
    Check(editor.Text=="日本語 한국어 中文 **bold**" && editor.SelectionStart==2 && editor.SelectionLength==3,"Content/selection changed");
    Check(second.Size==other && second.WindowScale==otherScale,"Other note changed");
   }
   foreach(ToolStripItem root in ((ContextMenuStrip)Field(note,"menu")).Items) { var sub=root as ToolStripMenuItem; if(sub==null) continue; foreach(ToolStripItem item in sub.DropDownItems) Check(!item.Text.StartsWith("吸附到") && item.Text!="跟随应用的当前窗口…","Old menu action remains"); }
   using(var picker=new ColorPickerDialog(Color.Purple)) { picker.ApplyWindowDpi(96,null); picker.ApplyWindowDpi(192,null); Check(picker.ClientSize==new Size(592,704),"Picker DPI layout"); }
   note.Collapse(); var ball=(BubbleWindow)Field(note,"bubble"); ball.ApplyWindowDpi(192,null); Check(ball.Size==new Size(80,80),"Bubble size"); note.Expand();
   second.Dispose(); Console.WriteLine("PASS: native WM_DPICHANGED 100/150/200 percent repeated; independent notes; text and selection; toolbar/popup/picker/bubble; simplified menu");
  } finally { app.Dispose(); }
 }
}
