using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.IO;
class InteractionChecks {
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 static void Check(bool condition,string message) { if(!condition) throw new Exception(message); }
 static object Field(object obj,string field) { return obj.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(obj); }
 static void Call(object obj,string method) { obj.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(obj,null); }
 [STAThread] static void Main() { try { Run(); } catch(Exception e) { if(e is TargetInvocationException && e.InnerException!=null) e=e.InnerException; Console.WriteLine(e.GetType().Name+": "+e.Message); Environment.ExitCode=1; } }
 static void Run() {
  SetProcessDPIAware();
  Environment.SetEnvironmentVariable("STICKY_DATA_DIRECTORY",Path.GetFullPath("dist/interaction-test-"+Guid.NewGuid().ToString("N")));
  Application.EnableVisualStyles(); Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
  var owner=new NotesApp(false);
  try {
   var note=owner.Windows[0]; note.Data.Text="日本語 한국어 español 🎬";
   Check(note.Width==note.Height && note.Width==UiMetrics.Px(420),"New note is not a larger square");
   int w=note.Width,h=note.Height;
   Point[] borders={new Point(1,h/2),new Point(w-2,h/2),new Point(w/2,1),new Point(w/2,h-2),new Point(5,5),new Point(w-6,5),new Point(5,h-6),new Point(w-6,h-6)};
   int[] hits={10,11,12,15,13,14,16,17};
   for(int i=0;i<borders.Length;i++) {
    Point screen=note.PointToScreen(borders[i]); int packed=(screen.Y<<16)|(screen.X&0xffff);
    Check(SendMessage(note.Handle,0x84,IntPtr.Zero,(IntPtr)packed).ToInt32()==hits[i],"Native resize hit test failed "+i);
   }
   note.Data.Locked=true; Check(note.ResizeHitTest(borders[0])==1,"Locked note still resizable"); note.Data.Locked=false;
   note.Size=new Size(UiMetrics.Px(460),UiMetrics.Px(360)); Check(note.Data.Width==note.Width && note.Data.Height==note.Height,"Resized dimensions not captured");
   Rectangle area=Screen.FromControl(note).WorkingArea;
   foreach(string edge in new[]{"top","bottom","left","right"}) {
    note.DockTo(edge); Call(note,"CancelFade");
    var tab=(EdgeTabWindow)Field(note,"edgeTab"); var handle=tab.Handle;
    Check(tab.Size==(edge=="top" || edge=="bottom"?new Size(UiMetrics.Px(tab.Owner??note,40),UiMetrics.Px(note,6)):new Size(UiMetrics.Px(note,6),UiMetrics.Px(note,40))),"Unexpected tab size: "+edge+" "+tab.Size);
    Check(NoteWindow.NearestEdge(note.Bounds,area)==edge,"Wrong screen edge "+edge);
    note.DetachEdge(); note.Location=new Point(area.Left+200,area.Top+200);
   }
   note.Collapse(); var ball=(BubbleWindow)Field(note,"bubble");
   Check(note.Data.Collapsed && !note.Visible && ball.Visible,"Collapse did not show bubble");
   Check(ball.Size==new Size(UiMetrics.Px(40),UiMetrics.Px(40)),"Unexpected bubble size "+ball.Size);
   Check(ball.Region!=null && ball.TopMost,"Bubble not circular or floating");
   note.Expand(); Check(note.Visible && !ball.Visible && !note.Data.Collapsed,"Expand failed");
   var editor=(RichTextBox)Field(note,"editor");
   Check(editor.ContextMenuStrip==Field(note,"menu"),"Editor menu not shared");
   foreach(ToolStripItem entry in editor.ContextMenuStrip.Items) Check(entry.Text!="复制" && entry.Text!="剪切" && entry.Text!="粘贴","Edit entry remains");
   foreach(ToolStripItem entry in editor.ContextMenuStrip.Items) Check(entry.Text!="外观" && entry.Text!="始终置顶" && entry.Text!="缩成悬浮球" && !entry.Text.StartsWith("新建") && !entry.Text.StartsWith("收起这张"),"Toolbar action duplicated in context menu");
   var appearance=(ContextMenuStrip)Field(note,"appearanceMenu");
   Check(appearance.Items.Count==1 && appearance.Items[0] is ToolStripControlHost,"Appearance cards missing");
   var panel=((ToolStripControlHost)appearance.Items[0]).Control;
   Check(panel.Width==UiMetrics.Px(264) && panel.Height==UiMetrics.Px(244),"Appearance panel is not compact");
   var opacity=(OpacitySlider)Field(panel,"opacitySlider"); opacity.Value=65;
   Check(Math.Abs(note.Opacity-.65)<.01 && Math.Abs(note.Data.Opacity-.65)<.01,"Opacity slider did not apply");
   note.DockTo("top"); Call(note,"CancelFade"); Check(Math.Abs(note.Opacity-.65)<.01,"Docking reset opacity"); note.DetachEdge();
   note.Collapse(); note.Expand(); Check(Math.Abs(note.Opacity-.65)<.01,"Collapse/expand reset opacity");
   note.BeginLiveResize();
   for(int step=0;step<20;step++) { note.Size=new Size(UiMetrics.Px(460)+step,UiMetrics.Px(360)+step); Check(note.Region==null,"Window region rebuilt during live resize"); }
   note.EndLiveResize(); Check(note.Region!=null && note.Data.Width==note.Width,"Final resize shape or dimensions not restored");
   opacity.Value=5; Check(Math.Abs(note.Opacity-.3)<.01,"Opacity lower bound missing"); opacity.Value=65;

   int cardCount=0; ChoiceButton rain=null;
   foreach(Control control in panel.Controls) { var choice=control as ChoiceButton; if(choice!=null && choice.StyleKey!=null) { cardCount++; Check(choice.StyleKey!="bubble" && choice.StyleKey!="engraving","Removed style is still selectable"); if(choice.StyleKey=="rain") rain=choice; } }
   Check(cardCount==3 && rain!=null,"Expected three material cards"); appearance.Show(note,new Point(30,30)); Application.DoEvents(); rain.PerformClick(); Check(note.Data.Style=="rain","Style card did not apply"); using(var preview=new Bitmap(panel.Width,panel.Height)) { panel.DrawToBitmap(preview,panel.ClientRectangle); preview.Save("dist/Sticky-UI-v5-appearance.png"); } appearance.Close(); var actions=(ContextMenuStrip)Field(note,"menu"); actions.Show(note,new Point(20,20)); Application.DoEvents(); using(var preview=new Bitmap(actions.Width,actions.Height)) { actions.DrawToBitmap(preview,actions.ClientRectangle); preview.Save("dist/Sticky-UI-v5-menu.png"); } foreach(ToolStripItem item in actions.Items) Check(item.Text!="恢复正方形尺寸","Removed reset-size action remains"); actions.Close();
   var choose=(Button)Field(panel,"customColorButton");
   foreach(string style in new[]{"rain","classic","pixel"}) {
    appearance.Close(); note.Data.Style=style; note.RefreshStyle(); ((AppearancePanel)panel).RefreshChoices();
    appearance.Show(note,new Point(30,30)); Application.DoEvents(); Check(choose.Visible,"Picker entry missing "+style); appearance.Close();
    Color original=note.SelectedColor;
    using(var picker=new ColorPickerDialog(original)) {
     picker.Show(note); Application.DoEvents();
     var plane=(ColorField)Field(picker,"field"); var hue=(ColorField)Field(picker,"hue");
     typeof(ColorField).GetMethod("OnMouseDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hue,new object[]{new MouseEventArgs(MouseButtons.Left,1,0,2,0)});
     typeof(ColorField).GetMethod("OnMouseUp",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hue,new object[]{new MouseEventArgs(MouseButtons.Left,1,0,2,0)});
     typeof(ColorField).GetMethod("OnMouseDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(plane,new object[]{new MouseEventArgs(MouseButtons.Left,1,plane.Width-1,0,0)});
     typeof(ColorField).GetMethod("OnMouseUp",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(plane,new object[]{new MouseEventArgs(MouseButtons.Left,1,plane.Width-1,0,0)});
     Check(picker.SelectedColor.ToArgb()==Color.Red.ToArgb(),"Visual color picking failed");
     var input=(TextBox)Field(picker,"hex"); input.Text="#8766C2";
     Check(picker.SelectedColor.ToArgb()==Color.FromArgb(135,102,194).ToArgb(),"HEX to RGB round trip failed");
     Check(note.SelectedColor.ToArgb()==original.ToArgb(),"Unconfirmed color changed note");
     input.Text="bad";
     foreach(Control c in picker.Controls) if(c is Button && c.Text=="应用颜色") ((Button)c).PerformClick();
     Check(picker.Visible,"Invalid HEX accepted");
     input.Text="#8766C2";
     using(var preview=new Bitmap(picker.Width,picker.Height)) { picker.DrawToBitmap(preview,picker.ClientRectangle); preview.Save("dist/Sticky-color-picker.png"); }
     picker.DialogResult=DialogResult.Cancel; picker.Close();
    }
    Check(note.SelectedColor.ToArgb()==original.ToArgb(),"Cancel changed color");
    note.ApplyCustomColor(Color.FromArgb(135,102,194)); Check(note.SelectedColor.ToArgb()==Color.FromArgb(135,102,194).ToArgb(),"Picker result not applied "+style);
   }
   Check(ColorField.FromHsv(0,1,1).ToArgb()==Color.Red.ToArgb() && ColorField.FromHsv(120,1,1).ToArgb()==Color.Lime.ToArgb(),"HSV primaries incorrect");
   Console.WriteLine("PASS: visual picker entry in all styles; HEX/RGB equivalence; invalid input rejected; cancel preserves original; custom colors apply");
   using(var old=new NoteWindow(owner,new NoteData { Style="bubble",Text="Keep this",Width=510,Height=350 })) Check(old.Data.Style=="classic" && old.Data.Text=="Keep this" && old.Width==510 && old.Height==350,"Legacy style migration changed content or size");
   using(var old=new NoteWindow(owner,new NoteData { Style="engraving",Text="Keep this too",Width=510,Height=350 })) Check(old.Data.Style=="classic" && old.Data.Text=="Keep this too","Sketch migration failed");
   var lines=new System.Text.StringBuilder(); for(int i=0;i<100;i++) lines.AppendLine("Line "+i+" 日本語 한국어 Español");
   editor.Text=lines.ToString(); editor.Select(0,0); editor.ScrollToCaret();
   int before=SendMessage(editor.Handle,0xCE,IntPtr.Zero,IntPtr.Zero).ToInt32();
   SendMessage(editor.Handle,0x20A,(IntPtr)(-120<<16),IntPtr.Zero);
   int after=SendMessage(editor.Handle,0xCE,IntPtr.Zero,IntPtr.Zero).ToInt32();
   Check(after>before,"Mouse wheel failed with hidden scrollbars");
   editor.Select(0,0); editor.ScrollToCaret();
   SendMessage(editor.Handle,0x100,(IntPtr)Keys.Next,IntPtr.Zero);
   Check(SendMessage(editor.Handle,0xCE,IntPtr.Zero,IntPtr.Zero).ToInt32()>0,"Page Down failed with hidden scrollbars");
   Check((GetWindowLong(editor.Handle,-16)&0x300000)==0,"Native scrollbar style still visible");
   Console.WriteLine("PASS: no duplicate toolbar actions; independent appearance menu; hidden native scrollbars; mouse wheel and Page Down on 100-line note");
   note.Data.AutoScreenDock=false; note.Data.AutoWindowDock=false;
   note.Location=new Point(area.Left+250,area.Top); Call(note,"FinishEdgeDrag");
   Check(note.Data.EdgeDock==null && note.follower==null,"Disabled snapping still active");
   Rectangle snapped,target=new Rectangle(500,300,600,400);
   Check(WindowFollower.SnapRectangle(new Rectangle(190,350,300,200),target,out snapped) && snapped.Right==target.Left,"Left window snap failed");
   Check(WindowFollower.SnapRectangle(new Rectangle(1110,350,300,200),target,out snapped) && snapped.Left==target.Right,"Right window snap failed");
   Check(WindowFollower.SnapRectangle(new Rectangle(600,90,300,200),target,out snapped) && snapped.Bottom==target.Top,"Top window snap failed");
   Check(WindowFollower.SnapRectangle(new Rectangle(600,710,300,200),target,out snapped) && snapped.Top==target.Bottom,"Bottom window snap failed");
   Check(!WindowFollower.SnapRectangle(new Rectangle(100,20,300,200),target,out snapped),"Distant window snapped");
   owner.Save();
   using(var stream=File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY"),"notes.xml"))) {
    var saved=(NoteStore)new System.Xml.Serialization.XmlSerializer(typeof(NoteStore)).Deserialize(stream);
    Check(Math.Abs(saved.Notes[0].Opacity-.65)<.01,"Opacity not persisted");
    using(var reopened=new NoteWindow(owner,saved.Notes[0])) Check(Math.Abs(reopened.Opacity-.65)<.01,"Opacity not restored on reopen");
   }
   Console.WriteLine("PASS: compact panel; live opacity, limits, persistence and reopening; dock/collapse preserve opacity; resize avoids region churn and restores shape");
   Check(File.ReadAllText(Path.Combine(Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY"),"notes.xml")).Contains("<AutoScreenDock>false</AutoScreenDock>"),"Preferences not saved");
   Console.WriteLine("PASS: four exact edge-tab sizes; collapse/expand; 40px bubble; shared action menu; disabled snapping; four window-edge geometries; preference persistence");
  } finally { Call(owner,"Quit"); }
 }
}
