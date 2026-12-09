using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
class RenderingChecks {
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder name,int count);
 [STAThread] static void Main() { try { Run(); } catch(Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); Environment.ExitCode=1; } } static void Run() {
  Application.EnableVisualStyles();
  using(var host=new Form { BackColor=Color.FromArgb(231,224,243),Size=new Size(500,300) }) {
   string[] icons={"add","settings","pin","bubble","close"};
   using(var sheet=new Bitmap(250,50)) using(var graphics=Graphics.FromImage(sheet)) {
    graphics.Clear(host.BackColor);
    for(int k=0;k<icons.Length;k++) using(var button=new NoteIconButton(icons[k]) { Size=new Size(42,42) }) {
     host.Controls.Add(button); button.CreateControl();
     using(var first=new Bitmap(42,42)) using(var repeat=new Bitmap(42,42)) {
      button.DrawToBitmap(first,button.ClientRectangle);
      for(int j=0;j<50;j++) { button.Invalidate(); button.DrawToBitmap(repeat,button.ClientRectangle); }
      for(int y=0;y<42;y++) for(int x=0;x<42;x++) if(first.GetPixel(x,y)!=repeat.GetPixel(x,y)) throw new Exception("Unstable repaint: "+icons[k]);
      graphics.DrawImage(repeat,k*50,4);
     }
    }
    sheet.Save("dist\\icons-fixed.png");
   }
   using(var editor=new NoteEditor()) {
    host.Controls.Add(editor); var handle=editor.Handle;
    var name=new StringBuilder(100); GetClassName(handle,name,100);
    if(!name.ToString().Contains("RICHEDIT50W")) throw new Exception("Wrong RichEdit engine: "+name);
    string sample="日语: 日本語 ドラマ一覧 🎬✨\n韩国: 한국어 가나다 ⭐\n西班牙语: español acción ¿Qué? 📝";
    editor.Text=sample;
    var fonts=new List<Font>();
    try {
     editor.ApplyScriptFonts(delegate(string family,float size,FontStyle style) { var font=new Font(family,size,style); fonts.Add(font); return font; });
     if(editor.Text!=sample) throw new Exception("Unicode text changed");
     editor.Select(sample.IndexOf("한"),1); if(editor.SelectionFont.Name!="Malgun Gothic") throw new Exception("Korean fallback missing");
     editor.Select(sample.IndexOf("🎬"),2); if(editor.SelectionFont.Name!="Segoe UI Emoji") throw new Exception("Emoji fallback missing");
     Console.WriteLine("PASS: 50 repaints x 5 icons; RICHEDIT50W; multilingual Unicode round trip; Korean and emoji fonts");
    } finally { foreach(var font in fonts) font.Dispose(); }
   }
  }
 }
}
