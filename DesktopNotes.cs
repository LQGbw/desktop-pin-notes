using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Text.RegularExpressions;


[assembly: System.Reflection.AssemblyVersion("0.5.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("0.5.0.9")]

static class Loc {
    static readonly string path=Path.Combine(Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DesktopNotes"),"language.txt");
    static string language=Read();
    static string Read() { try { return File.ReadAllText(path).Trim(); } catch { return "zh-Hans"; } }
    static readonly Dictionary<string,string> english=new Dictionary<string,string> {
        {"绑定窗口…", "Attach to a window…"},
        {"应用颜色", "Apply color"},
        {"拖动色板选色，下方色条切换色相", "Drag to choose a color; use the hue bar below"},
        {"颜色饱和度与明暗", "Color saturation and brightness"},
        {"色相", "Hue"},
        {"HEX（可选）", "HEX (optional)"},
        {"点击样式与颜色，即时应用", "Select a style or color to apply instantly"},
        {"完成", "Done"},
        {"吸附与跟随", "Docking and following"},
        {"拖到屏幕边缘时吸附", "Snap to screen edges when dragging"},
        {"拖到窗口边缘时吸附", "Snap to window edges when dragging"},
        {"吸附到底部", "Dock to bottom"},
        {"跟随这个窗口…", "Follow this window…"},
        {"跟随应用的当前窗口…", "Follow the app's active window…"},
        {"仅跟随选中的窗口；切换到同一应用的其他窗口时隐藏。", "Follow only the selected window; hide when another window of that app is active."},
        {"跟随所选进程的当前窗口；不支持浏览器单独标签页。", "Follow the selected process's active window, not individual browser tabs."},
        {"跟随 App…", "Follow an app…"},
        {"取消窗口跟随", "Detach from window"},
        {"需要辅助功能权限", "Accessibility permission needed"},
        {"请在系统设置的隐私与安全性 → 辅助功能中允许 Sticky，随后重新选择绑定。仅用于读取窗口位置。", "Allow Sticky in System Settings > Privacy & Security > Accessibility, then choose Attach again. Used only to read window geometry."},
        {"打开系统设置", "Open System Settings"},
        {"请在 10 秒内切换到目标窗口", "Switch to the target window within 10 seconds"},
        {"未选择目标，请重试", "No target selected. Try again."},
        {"跟随：", "Following: "},

        {"退出Sticky", "Quit Sticky"},
        {"便签", "Notes"},
        {"新建便签", "New note"},
        {"显示全部", "Show all"},
        {"隐藏全部", "Hide all"},
        {"编辑", "Edit"},
        {"撤销", "Undo"},
        {"重做", "Redo"},
        {"剪切", "Cut"},
        {"复制", "Copy"},
        {"粘贴", "Paste"},
        {"全选", "Select all"},
        {"原便签文件无法读取", "Cannot read saved notes"},
        {"已尝试保留原文件副本，本次将打开空白便签。", "A backup was attempted. A blank note will open."},
        {"便签暂时无法保存", "Cannot save notes"},
        {"删除这张便签？", "Delete this note?"},
        {"便签中的文字会被删除。", "The text in this note will be deleted."},
        {"取消", "Cancel"},
        {"删除", "Delete"},
        {"自动保存", "Autosaved"},
        {"便签颜色", "Note color"},
        {"雾蓝", "Misty blue"},
        {"薄荷", "Mint"},
        {"蜜桃", "Peach"},
        {"玫粉", "Rose"},
        {"暖白", "Warm white"},
        {"冷灰", "Cool gray"},
        {"暖橙", "Warm orange"},
        {"湖蓝", "Lake blue"},
        {"淡紫", "Lavender"},
        {"烟灰", "Smoke"},
        {"外观", "Appearance"},
        {"取消置顶", "Unpin"},
        {"缩成悬浮球", "Collapse to icon"},
        {"关闭便签（保留内容）", "Hide note (keep content)"},
        {"经典纸条", "Classic paper"},
        {"点阵", "Dots"},
        {"铅笔素描", "Pencil sketch"},
        {"水彩", "Watercolor"},
        {"泡泡玻璃", "Bubble glass"},
        {"便签样式", "Note style"},
        {"暖黄", "Warm yellow"},
        {"浅绿", "Light green"},
        {"浅蓝", "Light blue"},
        {"淡粉", "Light pink"},
        {"浅紫", "Light purple"},
        {"纸白", "Paper white"},
        {"自定义颜色", "Custom color"},
        {"不透明度", "Opacity"},
        {"便签操作", "Note actions"},
        {"始终置顶", "Always on top"},
        {"锁定位置和大小", "Lock position and size"},
        {"吸附到顶部", "Dock to top"},
        {"吸附到左侧", "Dock to left"},
        {"吸附到右侧", "Dock to right"},
        {"取消贴边吸附", "Detach from edge"},
        {"本层最前", "Bring forward"},
        {"本层最后", "Send backward"},
        {"快捷键与 Markdown", "Shortcuts and Markdown"},
        {"删除便签…", "Delete note…"},
        {"随手写，用快捷键排版", "Writing shortcuts"},
        {"已置顶 · 点击取消", "Pinned · click to unpin"},
        {"未置顶 · 点击置顶", "Unpinned · click to pin"},
        {"已置顶", "Pinned"},
        {"未置顶", "Unpinned"},
        {"Sticky · 已锁定", "Sticky · Locked"},
        {"点阵颜色", "Dot color"},
        {"材质颜色", "Material color"},
        {"护眼绿", "Soft green"},
        {"悬停展开 Sticky · 右键取消吸附", "Hover to reveal Sticky · right-click to detach"},
        {"展开贴边便签", "Reveal docked note"},
        {"单击展开 · 拖动移动 · 右键关闭", "Click to expand · drag to move · right-click to hide"},
        {"展开Sticky", "Expand Sticky"},
        {"展开便签", "Expand note"},
        {"关闭（保留内容）", "Hide (keep content)"},
        {"全局快捷键不可用", "Global shortcut unavailable"},
        {"快捷键可能被占用，请使用菜单栏显示全部。", "Shortcut may be in use. Use Show all in the menu bar or system tray."},
        {"语言已保存", "Language saved"},
        {"重新打开 Sticky 后生效，便签内容已保存。", "Reopen Sticky to apply. Your notes have been saved."},
        {"便签已经运行，请在任务栏右下角的托盘里找到黄色便签图标。", "Sticky is already running. Find its icon in the system tray."},
        {"Sticky · 双击显示全部", "Sticky · double-click to show all"},
        {"退出（保留内容）", "Quit (keep content)"},
        {"便签数据无法读取。将尝试恢复上一次保存的备份；原文件会尽可能保留。", "Cannot read notes. Trying the last backup while preserving the original file."},
        {"确定删除这张便签？", "Delete this note?"},
        {"删除便签", "Delete note"},
        {"新建便签    Ctrl+N", "New note    Ctrl+N"},
        {"锁定位置与大小", "Lock position and size"},
        {"自定义点阵颜色…", "Custom dot color…"},
        {"显示所有便签", "Show all notes"},
        {"收起这张（保留内容）", "Hide note (keep content)"},
        {"删除这张便签…", "Delete this note…"},
        {"自定义颜色…", "Custom color…"},
        {"置顶", "Pin"},
        {"Sticky · 锁定", "Sticky · Locked"},
        {"展开 Sticky 便签", "Expand Sticky note"},
        {"⌘ + / −：放大 / 缩小字号\n⌘0：恢复默认字号\n⌘1…6：设置当前行标题，重复按取消\n⌘B / ⌘I：粗体 / 斜体\n⌘`：行内代码\n\n也可直接输入 # 标题、## 二级标题，最多六级；**粗体**、*斜体* 和 `代码` 会实时呈现。标记保留，复制后仍是 Markdown。", "⌘⇧S: Show all notes (global)\n⌘ + / −: Font size\n⌘0: Reset size\n⌘1…6: Toggle heading\n⌘B / ⌘I: Bold / Italic\n⌘`: Inline code\n\n# headings, **bold**, *italic*, `code`. Markdown markers are preserved."},
        {"保存失败，内容仍在当前窗口中。请不要退出，检查磁盘空间及文件权限。\n\n", "Cannot save. Notes remain in the window. Check disk space and permissions before quitting.\n\n"},
        {"Ctrl + / -：放大 / 缩小字号\nCtrl+0：恢复字号\nCtrl+1…6：标题级别，再按取消\nCtrl+B / Ctrl+I：粗体 / 斜体\n\n支持 # 至 ###### 标题、**粗体**、*斜体* 和 `代码`，保留 Markdown 标记。", "Ctrl+Shift+S: Show all notes (global)\nCtrl + / -: Font size\nCtrl+0: Reset size\nCtrl+1…6: Toggle heading\nCtrl+B / Ctrl+I: Bold / Italic\n\n# headings, **bold**, *italic*, `code`. Markdown markers are preserved."}
    };
    internal static string T(string text) { string value; return language=="en" && english.TryGetValue(text,out value) ? value:text; }
    internal static ToolStripMenuItem Menu(Func<bool> save) {
        ToolStripMenuItem parent=new ToolStripMenuItem("Language / 语言");
        string[] codes={"zh-Hans","en"}, titles={"简体中文","English"};
        for(int i=0;i<codes.Length;i++) {
            string code=codes[i]; ToolStripMenuItem entry=new ToolStripMenuItem(titles[i]); entry.Checked=code==language;
            entry.Click+=delegate {
                if(!save()) return;
                try {
                    Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllText(path,code); language=code;
                    MessageBox.Show(T("语言已保存")+"\n"+T("重新打开 Sticky 后生效，便签内容已保存。"),"Sticky");
                } catch(Exception error) { MessageBox.Show(error.Message,"Sticky"); }
            }; parent.DropDownItems.Add(entry);
        } return parent;
    }
}

public class NoteData {
    public string Text = "";
    public int X = 100, Y = 100, Width = 320, Height = 300;
    public bool Pinned = true, Locked = false;
    public int ColorIndex = 0;
    public int CustomColorArgb = 0;
    public int FrostColorArgb = 0;
    public int DotColorArgb = 0;
    public float FontSize = 12;
    public string Style = "classic";
    public string EdgeDock = null;
    public bool Collapsed = false;
    public double Opacity = 1.0;
    public bool AutoScreenDock = true, AutoWindowDock = true;
    public int BallX = int.MinValue, BallY = int.MinValue;
}
public class NoteStore { public List<NoteData> Notes = new List<NoteData>(); }

static class Program {
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [STAThread] static void Main() {
        // Must run before creating any windows: avoid Windows stretching a 96-DPI bitmap.
        DpiWindow.EnableAwareness();
        bool first;
        using (Mutex mutex = new Mutex(true, "Local\\DesktopNotes.TextNotes.V1", out first)) {
            if (!first) { MessageBox.Show(Loc.T("便签已经运行，请在任务栏右下角的托盘里找到黄色便签图标。"), "Sticky"); return; }
            if (!String.IsNullOrEmpty(Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY"))) Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NotesApp());
        }
    }
}

sealed class SoftMenuRenderer : ToolStripProfessionalRenderer {
    internal SoftMenuRenderer() { RoundedEdges=false; }
    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) { e.Graphics.Clear(Color.FromArgb(252,252,253)); }
    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { using(var brush=new SolidBrush(Color.FromArgb(252,252,253))) e.Graphics.FillRectangle(brush,e.AffectedBounds); }
    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) {
        e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using(var path=NoteIconButton.Rounded(new RectangleF(.5F,.5F,e.ToolStrip.Width-1,e.ToolStrip.Height-1),UiMetrics.Px(10)))
        using(var pen=new Pen(Color.FromArgb(221,225,230))) e.Graphics.DrawPath(pen,path);
    }
    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e) {
        if(!e.Item.Selected || !e.Item.Enabled) return;
        e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using(var path=NoteIconButton.Rounded(new RectangleF(3,1,e.Item.Width-6,e.Item.Height-2),UiMetrics.Px(6)))
        using(var brush=new SolidBrush(Color.FromArgb(232,239,236))) e.Graphics.FillPath(brush,path);
    }
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
        e.TextColor=!e.Item.Enabled?Color.Gray:e.Item.Text.StartsWith(Loc.T("删除"))?Color.FromArgb(181,64,64):Color.FromArgb(48,57,65);
        base.OnRenderItemText(e);
    }
    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e) {
        using(var pen=new Pen(Color.FromArgb(233,235,238))) e.Graphics.DrawLine(pen,12,e.Item.Height/2,e.Item.Width-12,e.Item.Height/2);
    }
    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e) {
        var r=e.ImageRectangle; e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using(var p=new Pen(Color.FromArgb(44,102,83),2)) e.Graphics.DrawLines(p,new Point[]{new Point(r.Left+2,r.Top+r.Height/2),new Point(r.Left+r.Width/2-1,r.Bottom-3),new Point(r.Right-1,r.Top+3)});
    }
}
static class MenuDesign {
    internal static void Apply(ToolStripDropDown menu) {
        menu.Renderer=new SoftMenuRenderer(); menu.BackColor=Color.FromArgb(252,252,253);
        var dropdown=menu as ToolStripDropDownMenu;
        if(dropdown!=null) { dropdown.ShowImageMargin=false; dropdown.ShowCheckMargin=menu.Items.Count==0 || !(menu.Items[0] is ToolStripControlHost); }
        if(menu.Items.Count>0 && !(menu.Items[0] is ToolStripControlHost)) menu.Padding=new Padding(UiMetrics.Px(5));
        Action shape=delegate { if(menu.Width>1 && menu.Height>1) using(var path=NoteIconButton.Rounded(new RectangleF(0,0,menu.Width,menu.Height),UiMetrics.Px(10))) { Region old=menu.Region; menu.Region=new Region(path); if(old!=null) old.Dispose(); } };
        menu.SizeChanged+=delegate { shape(); }; shape();
        foreach(ToolStripItem item in menu.Items) {
            if(item is ToolStripSeparator || item is ToolStripControlHost) continue;
            item.Padding=new Padding(UiMetrics.Px(10),UiMetrics.Px(7),UiMetrics.Px(10),UiMetrics.Px(7));
            var entry=item as ToolStripMenuItem;
            if(entry!=null && entry.HasDropDownItems) Apply(entry.DropDown);
        }
    }
}
sealed class ChoiceButton : Button {
    internal string StyleKey;
    internal Color Swatch;
    internal bool Chosen;
    bool hover;
    internal ChoiceButton() { FlatStyle=FlatStyle.Flat; FlatAppearance.BorderSize=0; Cursor=Cursors.Hand; SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true); }
    protected override void OnMouseEnter(EventArgs e) { hover=true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover=false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var box=new RectangleF(1,1,Width-3,Height-3);
        using(var path=NoteIconButton.Rounded(box,UiMetrics.Px(this,8))) {
            using(var b=new SolidBrush(StyleKey==null?Swatch:Chosen?Color.FromArgb(235,243,239):hover?Color.FromArgb(242,245,247):Color.White)) g.FillPath(b,path);
            using(var p=new Pen(Chosen?Color.FromArgb(48,111,87):Color.FromArgb(222,227,231),Chosen?2:1)) g.DrawPath(p,path);
        }
        if(StyleKey!=null) {
            Rectangle sample=new Rectangle(UiMetrics.Px(this,8),UiMetrics.Px(this,6),Width-UiMetrics.Px(this,16),UiMetrics.Px(this,18));
            if(StyleKey=="pixel") Halftone.Draw(g,sample,Color.FromArgb(148,158,221));
            else if(StyleKey=="classic") { using(var b=new SolidBrush(NotesApp.Colors[0])) g.FillRectangle(b,sample); }
            else NoteMaterial.Draw(g,sample,StyleKey,StyleKey=="rain"?Color.SteelBlue:StyleKey=="bubble"?Color.MediumPurple:Color.Gray);
            TextRenderer.DrawText(g,Text,Font,new Rectangle(0,UiMetrics.Px(this,27),Width,UiMetrics.Px(this,22)),Color.FromArgb(51,61,70),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
        } else if(Chosen) {
            Color ink=Swatch.GetBrightness()<.5F?Color.White:Color.FromArgb(36,68,55);
            using(var p=new Pen(ink,2)) g.DrawLines(p,new Point[]{new Point(Width/2-5,Height/2),new Point(Width/2-1,Height/2+4),new Point(Width/2+6,Height/2-4)});
        }
        if(Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-4,-4));
    }
}
sealed class BufferedPanel : Panel {
    internal BufferedPanel() { DoubleBuffered=true; ResizeRedraw=true; }
}
sealed class OpacitySlider : Control {
    int value=100;
    internal event EventHandler ValueChanged;
    internal int Value {
        get { return value; }
        set { int next=Math.Max(30,Math.Min(100,value)); if(this.value==next) return; this.value=next; Invalidate(); if(ValueChanged!=null) ValueChanged(this,EventArgs.Empty); }
    }
    internal OpacitySlider() { SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true); TabStop=true; Cursor=Cursors.Hand; AccessibleRole=AccessibleRole.Slider; }
    void SetFromX(int x) { int inset=UiMetrics.Px(this,8); Value=30+(int)Math.Round(70.0*(x-inset)/Math.Max(1,Width-2*inset)); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if(e.Button!=MouseButtons.Left) return; Focus(); Capture=true; SetFromX(e.X); }
    protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if(Capture && e.Button==MouseButtons.Left) SetFromX(e.X); }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if(e.Button==MouseButtons.Left) Capture=false; }
    protected override bool IsInputKey(Keys keyData) { return keyData==Keys.Left || keyData==Keys.Right || keyData==Keys.Home || keyData==Keys.End || base.IsInputKey(keyData); }
    protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if(e.KeyCode==Keys.Left) Value-=5; else if(e.KeyCode==Keys.Right) Value+=5; else if(e.KeyCode==Keys.Home) Value=30; else if(e.KeyCode==Keys.End) Value=100; else return; e.Handled=true; }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics; g.Clear(Parent.BackColor); g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int inset=UiMetrics.Px(this,8),y=Height/2,x=inset+(Width-2*inset)*(value-30)/70,r=UiMetrics.Px(this,6);
        using(var track=new Pen(Color.FromArgb(220,227,223),UiMetrics.Px(this,4))) { track.StartCap=track.EndCap=System.Drawing.Drawing2D.LineCap.Round; g.DrawLine(track,inset,y,Width-inset,y); }
        using(var fill=new Pen(Color.FromArgb(51,112,88),UiMetrics.Px(this,4))) { fill.StartCap=fill.EndCap=System.Drawing.Drawing2D.LineCap.Round; g.DrawLine(fill,inset,y,x,y); }
        using(var fill=new SolidBrush(Color.White)) g.FillEllipse(fill,x-r,y-r,r*2,r*2);
        using(var border=new Pen(Color.FromArgb(51,112,88),UiMetrics.Px(this,1))) g.DrawEllipse(border,x-r,y-r,r*2,r*2);
        if(Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-1,-1));
    }
}
sealed class ColorField : Control {
    internal bool HueOnly;
    internal double Hue, Saturation, Brightness=1;
    internal event EventHandler Changed;
    internal ColorField() { SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true); TabStop=true; Cursor=Cursors.Cross; }
    internal static Color FromHsv(double hue,double saturation,double brightness) {
        double h=((hue%360)+360)%360/60, c=brightness*saturation, x=c*(1-Math.Abs(h%2-1)),m=brightness-c;
        double r=0,g=0,b=0;
        if(h<1) { r=c;g=x; } else if(h<2) { r=x;g=c; } else if(h<3) { g=c;b=x; } else if(h<4) { g=x;b=c; } else if(h<5) { r=x;b=c; } else { r=c;b=x; }
        return Color.FromArgb((int)Math.Round((r+m)*255),(int)Math.Round((g+m)*255),(int)Math.Round((b+m)*255));
    }
    internal Color SelectedColor { get { return FromHsv(Hue,Saturation,Brightness); } }
    internal void SetColor(Color c) { Hue=c.GetHue(); double max=Math.Max(c.R,Math.Max(c.G,c.B)),min=Math.Min(c.R,Math.Min(c.G,c.B)); Brightness=max/255; Saturation=max==0?0:(max-min)/max; Invalidate(); }
    void ChangeAt(Point p) {
        double x=Math.Max(0,Math.Min(1,p.X/(double)Math.Max(1,Width-1)));
        if(HueOnly) Hue=x*359; else { Saturation=x; Brightness=1-Math.Max(0,Math.Min(1,p.Y/(double)Math.Max(1,Height-1))); }
        Invalidate(); if(Changed!=null) Changed(this,EventArgs.Empty);
    }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if(e.Button==MouseButtons.Left) { Focus(); Capture=true; ChangeAt(e.Location); } }
    protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if(Capture && e.Button==MouseButtons.Left) ChangeAt(e.Location); }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if(e.Button==MouseButtons.Left) Capture=false; }
    protected override bool IsInputKey(Keys key) { return key==Keys.Left || key==Keys.Right || key==Keys.Up || key==Keys.Down || base.IsInputKey(key); }
    protected override void OnKeyDown(KeyEventArgs e) {
        base.OnKeyDown(e); if(e.KeyCode!=Keys.Left && e.KeyCode!=Keys.Right && e.KeyCode!=Keys.Up && e.KeyCode!=Keys.Down) return;
        if(HueOnly) Hue=(Hue+(e.KeyCode==Keys.Left || e.KeyCode==Keys.Down?-3:3)+360)%360;
        else { if(e.KeyCode==Keys.Left || e.KeyCode==Keys.Right) Saturation=Math.Max(0,Math.Min(1,Saturation+(e.KeyCode==Keys.Left?-.02:.02))); else Brightness=Math.Max(0,Math.Min(1,Brightness+(e.KeyCode==Keys.Down?-.02:.02))); }
        Invalidate(); if(Changed!=null) Changed(this,EventArgs.Empty); e.Handled=true;
    }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics;
        if(HueOnly) {
            for(int x=0;x<Width;x++) using(var pen=new Pen(FromHsv(x*359.0/Math.Max(1,Width-1),1,1))) g.DrawLine(pen,x,0,x,Height);
            int position=(int)(Hue/359*(Width-1)); using(var pen=new Pen(Color.White,3)) g.DrawRectangle(pen,Math.Max(1,position-3),1,6,Height-3);
        } else {
            using(var gradient=new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle,Color.White,FromHsv(Hue,1,1),0F)) g.FillRectangle(gradient,ClientRectangle);
            using(var shade=new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle,Color.Transparent,Color.Black,90F)) g.FillRectangle(shade,ClientRectangle);
            int x=(int)(Saturation*(Width-1)),y=(int)((1-Brightness)*(Height-1)),r=UiMetrics.Px(this,5); g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(var pen=new Pen(Color.Black,3)) g.DrawEllipse(pen,x-r,y-r,r*2,r*2); using(var pen=new Pen(Color.White,2)) g.DrawEllipse(pen,x-r,y-r,r*2,r*2);
        }
        if(Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-1,-1));
    }
}
sealed class ColorPickerDialog : DpiWindow {
    readonly ColorField field,hue;
    readonly Panel swatch;
    readonly TextBox hex;
    readonly Label rgb;
    bool updating;
    internal Color SelectedColor { get { return field.SelectedColor; } }
    internal ColorPickerDialog(Color initial) {
        AutoScaleMode=AutoScaleMode.None; ClientSize=new Size(UiMetrics.Px(this,296),UiMetrics.Px(this,352)); BackColor=Color.FromArgb(252,252,253); Font=new Font("Microsoft YaHei UI",9F);
        Text=Loc.T("自定义颜色"); FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; StartPosition=FormStartPosition.CenterParent;
        using(var path=NoteIconButton.Rounded(new RectangleF(0,0,Width,Height),UiMetrics.Px(this,12))) Region=new Region(path);
        Controls.Add(new Label { Text=Loc.T("自定义颜色"),Bounds=Box(16,12,264,24) });
        Controls.Add(new Label { Text=Loc.T("拖动色板选色，下方色条切换色相"),Bounds=Box(16,38,264,22),ForeColor=Color.DimGray });
        field=new ColorField { Bounds=Box(16,66,264,144),AccessibleName=Loc.T("颜色饱和度与明暗") }; field.SetColor(initial);
        hue=new ColorField { Bounds=Box(16,220,264,16),HueOnly=true,Hue=field.Hue,AccessibleName=Loc.T("色相") };
        swatch=new Panel { Bounds=Box(16,248,36,40) };
        hex=new TextBox { Bounds=Box(66,248,102,24),MaxLength=7,AccessibleName="HEX" };
        rgb=new Label { Bounds=Box(66,274,214,22),ForeColor=Color.DimGray };
        Controls.Add(new Label { Text=Loc.T("HEX（可选）"),Bounds=Box(178,250,102,24),ForeColor=Color.DimGray });
        var cancel=new Button { Text=Loc.T("取消"),Bounds=Box(88,308,88,28),DialogResult=DialogResult.Cancel,FlatStyle=FlatStyle.Flat };
        var ok=new Button { Text=Loc.T("应用颜色"),Bounds=Box(188,308,92,28),FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(42,93,75),ForeColor=Color.White };
        Controls.AddRange(new Control[]{field,hue,swatch,hex,rgb,cancel,ok}); AcceptButton=ok; CancelButton=cancel;
        hue.Changed+=delegate { field.Hue=hue.Hue; field.Invalidate(); RefreshPreview(); };
        field.Changed+=delegate { RefreshPreview(); };
        hex.TextChanged+=delegate { if(updating) return; if(Regex.IsMatch(hex.Text,"^#[0-9a-fA-F]{6}$")) { field.SetColor(ColorTranslator.FromHtml(hex.Text)); hue.Hue=field.Hue; hue.Invalidate(); swatch.BackColor=field.SelectedColor; hex.BackColor=Color.White; UpdateRgb(); } else hex.BackColor=Color.MistyRose; };
        ok.Click+=delegate { if(!Regex.IsMatch(hex.Text,"^#[0-9a-fA-F]{6}$")) { hex.Focus(); return; } DialogResult=DialogResult.OK; Close(); };
        RefreshPreview();
    }
    Rectangle Box(int x,int y,int w,int h) { return new Rectangle(UiMetrics.Px(this,x),UiMetrics.Px(this,y),UiMetrics.Px(this,w),UiMetrics.Px(this,h)); }
    void UpdateRgb() { Color c=SelectedColor; rgb.Text="RGB  "+c.R+", "+c.G+", "+c.B; }
    void RefreshPreview() { updating=true; Color c=SelectedColor; hex.Text=String.Format("#{0:X2}{1:X2}{2:X2}",c.R,c.G,c.B); hex.BackColor=Color.White; swatch.BackColor=c; UpdateRgb(); updating=false; }
}
sealed class AppearancePanel : UserControl {
    internal float NoteScale { get { return note==null?UiMetrics.Scale:note.WindowScale; } }
    readonly NoteWindow note;
    readonly List<ChoiceButton> styles=new List<ChoiceButton>(),colors=new List<ChoiceButton>();
    readonly Button customColorButton;
    readonly OpacitySlider opacitySlider;
    readonly Label opacityLabel;
    readonly ToolTip tips=new ToolTip();
    internal AppearancePanel(NoteWindow note) {
        this.note=note; AutoScaleMode=AutoScaleMode.None; Size=new Size(UiMetrics.Px(this,264),UiMetrics.Px(this,244)); BackColor=Color.FromArgb(252,252,253); Font=new Font("Microsoft YaHei UI",9F);
        LabelAt(Loc.T("外观"),12,8,240,20,true);
        string[] keys={"classic","pixel","rain"}; string[] names={"经典纸条","点阵","水彩"};
        for(int i=0;i<keys.Length;i++) {
            string key=keys[i]; var b=new ChoiceButton { StyleKey=key,Text=Loc.T(names[i]),AccessibleName=Loc.T(names[i]),Bounds=Rect(12+i*82,36,76,52) };
            b.Click+=delegate { note.Data.Style=key; Changed(); }; styles.Add(b); Controls.Add(b);
        }
        LabelAt(Loc.T("便签颜色"),12,96,240,18,false);
        for(int i=0;i<6;i++) {
            int index=i; var b=new ChoiceButton { Bounds=Rect(12+i*41,120,32,24) };
            b.Click+=delegate { if(note.Data.Style=="pixel") note.Data.DotColorArgb=NotesApp.DotColors[index].ToArgb(); else if(note.IsMaterial) note.Data.FrostColorArgb=NotesApp.FrostColors[index].ToArgb(); else { note.Data.ColorIndex=index; note.Data.CustomColorArgb=0; } Changed(); };
            colors.Add(b); Controls.Add(b);
        }
        customColorButton=new Button { Bounds=Rect(12,152,240,26),Text=Loc.T("自定义颜色…"),FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(234,242,238),Cursor=Cursors.Hand,AccessibleName=Loc.T("自定义颜色") };
        customColorButton.FlatAppearance.BorderColor=Color.FromArgb(210,224,216); Controls.Add(customColorButton);
        customColorButton.Click+=delegate { note.OpenColorPicker(); RefreshChoices(); };
        opacityLabel=LabelAt("",12,186,240,18,false);
        opacitySlider=new OpacitySlider { Bounds=Rect(12,208,240,24),AccessibleName=Loc.T("不透明度") };
        Controls.Add(opacitySlider);
        opacitySlider.ValueChanged+=delegate { note.Data.Opacity=opacitySlider.Value/100.0; note.ApplyOpacity(); note.app.Changed(); opacityLabel.Text=Loc.T("不透明度")+"  "+opacitySlider.Value+"%"; };
        RefreshChoices();
    }
    Rectangle Rect(int x,int y,int w,int h) { return new Rectangle(UiMetrics.Px(this,x),UiMetrics.Px(this,y),UiMetrics.Px(this,w),UiMetrics.Px(this,h)); }
    Label LabelAt(string text,int x,int y,int w,int h,bool title) {
        var label=new Label { Text=text,Bounds=Rect(x,y,w,h),ForeColor=Color.FromArgb(75,86,96),TextAlign=ContentAlignment.MiddleLeft };
        if(title) label.Font=new Font(Font.FontFamily,10F,FontStyle.Bold); Controls.Add(label); return label;
    }
    void Changed() { note.RefreshStyle(); note.app.Changed(); RefreshChoices(); }
    internal void RefreshChoices() {
        opacitySlider.Value=(int)Math.Round(note.SavedOpacity*100); opacityLabel.Text=Loc.T("不透明度")+"  "+opacitySlider.Value+"%";
        foreach(var b in styles) { b.Chosen=b.StyleKey==note.Data.Style; b.Invalidate(); }
        Color[] palette=note.Data.Style=="pixel"?NotesApp.DotColors:note.IsMaterial?NotesApp.FrostColors:NotesApp.Colors;
        Color selected=note.Data.Style=="pixel"?note.DotInk:note.IsMaterial?note.FrostInk:note.NoteColor;
        for(int i=0;i<colors.Count;i++) { var b=colors[i]; b.Visible=i<palette.Length; if(b.Visible) { Color swatch=palette[i]; b.Swatch=swatch; b.Chosen=swatch.ToArgb()==selected.ToArgb(); b.AccessibleName=ColorTranslator.ToHtml(swatch); tips.SetToolTip(b,b.AccessibleName); b.Invalidate(); } }
    }
    protected override void Dispose(bool disposing) { if(disposing) tips.Dispose(); base.Dispose(disposing); }
}
static class NoteDialog {
    internal static bool Confirm(Form owner,string title,string body) { return Show(owner,title,body,true)==DialogResult.OK; }
    internal static void Information(Form owner,string title,string body) { Show(owner,title,body,false); }
    static DialogResult Show(Form owner,string title,string body,bool confirm) {
        using(var dialog=new DpiWindow { Text=title,FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.CenterParent,ShowInTaskbar=false,AutoScaleMode=AutoScaleMode.None,ClientSize=new Size(UiMetrics.Px(380),UiMetrics.Px(confirm?190:300)),BackColor=Color.FromArgb(252,252,253),Font=new Font("Microsoft YaHei UI",10F) }) {
            using(var path=NoteIconButton.Rounded(new RectangleF(0,0,dialog.Width,dialog.Height),UiMetrics.Px(14))) dialog.Region=new Region(path);
            var heading=new Label { Text=title,Bounds=new Rectangle(UiMetrics.Px(24),UiMetrics.Px(20),UiMetrics.Px(332),UiMetrics.Px(30)),Font=new Font(dialog.Font.FontFamily,13F,FontStyle.Bold) };
            var content=new Label { Text=body,Bounds=new Rectangle(UiMetrics.Px(24),UiMetrics.Px(62),UiMetrics.Px(332),dialog.Height-UiMetrics.Px(126)),ForeColor=Color.FromArgb(83,93,103) };
            var ok=new Button { Text=Loc.T(confirm?"删除":"完成"),DialogResult=DialogResult.OK,FlatStyle=FlatStyle.Flat,BackColor=confirm?Color.FromArgb(176,66,66):Color.FromArgb(39,88,72),ForeColor=Color.White,Bounds=new Rectangle(dialog.Width-UiMetrics.Px(118),dialog.Height-UiMetrics.Px(52),UiMetrics.Px(94),UiMetrics.Px(32)) }; ok.FlatAppearance.BorderSize=0;
            var cancel=new Button { Text=Loc.T("取消"),DialogResult=DialogResult.Cancel,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(dialog.Width-UiMetrics.Px(224),dialog.Height-UiMetrics.Px(52),UiMetrics.Px(94),UiMetrics.Px(32)),Visible=confirm }; cancel.FlatAppearance.BorderColor=Color.FromArgb(220,224,228);
            dialog.Controls.AddRange(new Control[]{heading,content,ok,cancel}); dialog.AcceptButton=confirm?cancel:ok; dialog.CancelButton=confirm?cancel:ok;
            return dialog.ShowDialog(owner);
        }
    }
}

// .NET Framework 4.x: explicitly handle per-window DPI instead of bitmap stretching.
class DpiWindow : Form {
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [DllImport("shcore.dll")] static extern int SetProcessDpiAwareness(int awareness);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr window);
    [StructLayout(LayoutKind.Sequential)] struct DpiRect { public int Left,Top,Right,Bottom; }
    internal float WindowScale=UiMetrics.Scale;
    bool scaling;
    readonly List<Font> dpiFonts=new List<Font>();
    internal static void EnableAwareness() {
        try { if(SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch(EntryPointNotFoundException) { }
        try { if(SetProcessDpiAwareness(2)==0) return; } catch(DllNotFoundException) { } catch(EntryPointNotFoundException) { }
        SetProcessDPIAware();
    }
    protected override void OnShown(EventArgs e) {
        base.OnShown(e);
        try { uint dpi=GetDpiForWindow(Handle); if(dpi>0) ApplyWindowDpi((int)dpi,null); } catch(EntryPointNotFoundException) { }
    }
    internal void ApplyWindowDpi(int dpi,Rectangle? suggested) {
        if(scaling || dpi<48 || dpi>768) return;
        float next=dpi/96F,ratio=next/WindowScale;
        if(Math.Abs(ratio-1)<.001F) { if(suggested.HasValue) Bounds=suggested.Value; return; }
        scaling=true; SuspendLayout();
        try {
            WindowScale=next;
            Size min=MinimumSize,max=MaximumSize;
            MinimumSize=Size.Empty; MaximumSize=Size.Empty;
            Scale(new SizeF(ratio,ratio));
            ScaleFonts(this,ratio);
            MinimumSize=new Size((int)Math.Round(min.Width*ratio),(int)Math.Round(min.Height*ratio));
            MaximumSize=new Size((int)Math.Round(max.Width*ratio),(int)Math.Round(max.Height*ratio));
            if(suggested.HasValue) Bounds=suggested.Value;
            OnWindowDpiChanged(ratio);
        } finally { ResumeLayout(true); scaling=false; }
        Invalidate(true);
    }
    internal void ScaleFonts(Control root,float ratio) {
        // Snapshot inherited fonts before assigning parents so children scale exactly once.
        var controls=new List<Control>(); var fonts=new List<Font>();
        CollectFonts(root,controls,fonts,ratio);
        for(int i=0;i<controls.Count;i++) controls[i].Font=fonts[i];
        dpiFonts.AddRange(fonts);
    }
    static void CollectFonts(Control root,List<Control> controls,List<Font> fonts,float ratio) {
        controls.Add(root); fonts.Add(new Font(root.Font.FontFamily,root.Font.Size*ratio,root.Font.Style));
        foreach(Control child in root.Controls) CollectFonts(child,controls,fonts,ratio);
    }
    protected override void Dispose(bool disposing) {
        base.Dispose(disposing);
        if(disposing) { foreach(Font font in dpiFonts) font.Dispose(); dpiFonts.Clear(); }
    }
    protected virtual void OnWindowDpiChanged(float ratio) {
        if(Region!=null) {
            using(var path=NoteIconButton.Rounded(new RectangleF(0,0,Width,Height),UiMetrics.Px(this,12))) {
                Region old=Region; Region=new Region(path); old.Dispose();
            }
        }
    }
    protected override void WndProc(ref Message m) {
        if(m.Msg==0x2E0 && m.LParam!=IntPtr.Zero) {
            var rect=(DpiRect)Marshal.PtrToStructure(m.LParam,typeof(DpiRect));
            ApplyWindowDpi((int)(m.WParam.ToInt64()&0xffff),Rectangle.FromLTRB(rect.Left,rect.Top,rect.Right,rect.Bottom));
            m.Result=IntPtr.Zero; return;
        }
        base.WndProc(ref m);
    }
}

static class UiMetrics {
    internal static readonly float Scale=ReadScale();
    static float ReadScale() { using(var g=Graphics.FromHwnd(IntPtr.Zero)) return g.DpiX/96F; }
    internal static float For(Control control) {
        var window=control.FindForm() as DpiWindow;
        for(Control current=control;current!=null;current=current.Parent) {
            var appearance=current as AppearancePanel; if(appearance!=null) return appearance.NoteScale;
        }
        return window==null ? Scale : window.WindowScale;
    }
    internal static int Px(Control control,float value) { return Math.Max(0,(int)Math.Round(value*For(control))); }
    internal static Padding Insets(Control control,int left,int top,int right,int bottom) { return new Padding(Px(control,left),Px(control,top),Px(control,right),Px(control,bottom)); }
    internal static int Px(float value) { return Math.Max(0,(int)Math.Round(value*Scale)); }
    internal static Padding Insets(int left,int top,int right,int bottom) { return new Padding(Px(left),Px(top),Px(right),Px(bottom)); }
}

class NotesApp : ApplicationContext {
    internal readonly List<NoteWindow> Windows = new List<NoteWindow>();
    readonly string folder = Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DesktopNotes");
    readonly NotifyIcon tray;
    readonly WakeHotKey hotKey;
    readonly System.Windows.Forms.Timer timer;
    bool dirty, warned, exiting;
    bool restoring=true;
    internal static readonly Color[] Colors = { Color.FromArgb(255,243,190), Color.FromArgb(219,235,214), Color.FromArgb(222,234,251), Color.FromArgb(245,224,233) };
    internal static readonly Color[] DotColors = { Color.FromArgb(105,115,204), Color.FromArgb(102,184,158), Color.FromArgb(209,156,110), Color.FromArgb(199,120,158), Color.FromArgb(199,196,176), Color.FromArgb(130,143,161) };
    internal static readonly Color[] FrostColors = { Color.FromArgb(245,89,20), Color.FromArgb(46,138,204), Color.FromArgb(56,166,120), Color.FromArgb(199,87,133), Color.FromArgb(135,102,194), Color.FromArgb(110,122,133) };
    string StorePath { get { return Path.Combine(folder, "notes.xml"); } }
    internal NotesApp(bool registerHotKey = true) {
        Directory.CreateDirectory(folder);
        tray = new NotifyIcon();
        using (Bitmap bitmap = new Bitmap(32,32)) {
            using (Graphics g = Graphics.FromImage(bitmap)) {
                g.Clear(Color.Transparent);
                StickyBrand.Draw(g,new Rectangle(0,0,32,32));
            }
            IntPtr handle = bitmap.GetHicon();
            using (Icon icon = Icon.FromHandle(handle)) { tray.Icon = (Icon)icon.Clone(); }
            DestroyIcon(handle);
        }
        tray.Text = Loc.T("Sticky · 双击显示全部");
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add(Loc.T("新建便签"), null, delegate { Create(null); });
        menu.Items.Add(Loc.T("显示全部"), null, delegate { ShowAll(); });
        menu.Items.Add(Loc.T("隐藏全部"), null, delegate { HideAll(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Loc.T("退出（保留内容）"), null, delegate { Quit(); });
        menu.Items.Add(Loc.Menu(Save));
        MenuDesign.Apply(menu); tray.ContextMenuStrip = menu;
        if(registerHotKey) hotKey=new WakeHotKey(ShowAll);
        tray.DoubleClick += delegate { ShowAll(); };
        tray.Visible = true;
        timer = new System.Windows.Forms.Timer { Interval = 600 };
        timer.Tick += delegate { timer.Stop(); Save(); };
        NoteStore store = Load();
        foreach (NoteData data in store.Notes) Create(data);
        if (Windows.Count == 0) Create(null);
        restoring=false; Changed();
    }
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr icon);
    NoteStore Load() {
        if (!File.Exists(StorePath)) return new NoteStore();
        try { using (FileStream stream = File.OpenRead(StorePath)) return (NoteStore)new XmlSerializer(typeof(NoteStore)).Deserialize(stream); }
        catch {
            try { File.Copy(StorePath, StorePath + ".unreadable-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")); } catch { }
            MessageBox.Show(Loc.T("便签数据无法读取。将尝试恢复上一次保存的备份；原文件会尽可能保留。"), "Sticky");
            try { using (FileStream stream = File.OpenRead(StorePath + ".bak")) return (NoteStore)new XmlSerializer(typeof(NoteStore)).Deserialize(stream); }
            catch { return new NoteStore(); }
        }
    }
    internal void Create(NoteData data) {
        if (data == null) {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            int side=Math.Min(UiMetrics.Px(420),Math.Min(area.Width,area.Height));
            data = new NoteData { X = area.Left + 80 + (Windows.Count % 8)*24, Y = area.Top + 80 + (Windows.Count % 8)*24, Width=side, Height=side };
        }
        NoteWindow window = new NoteWindow(this, data);
        Windows.Add(window); if (data.Collapsed) window.Collapse(); else window.Show(); Changed();
    }
    internal void Changed() { dirty = true; if(restoring) return; timer.Stop(); timer.Start(); }
    internal bool Save() {
        if (restoring || !dirty) return true;
        try {
            NoteStore store = new NoteStore();
            foreach (NoteWindow window in Windows) store.Notes.Add(window.Data);
            string temp = StorePath + ".tmp";
            using (FileStream stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None)) {
                new XmlSerializer(typeof(NoteStore)).Serialize(stream, store);
                stream.Flush(true);
            }
            if (File.Exists(StorePath)) File.Replace(temp, StorePath, StorePath + ".bak");
            else File.Move(temp, StorePath);
            dirty = false; warned = false; return true;
        } catch (Exception error) {
            if (!warned) { warned = true; MessageBox.Show(Loc.T("保存失败，内容仍在当前窗口中。请不要退出，检查磁盘空间及文件权限。\n\n") + error.Message, "Sticky"); }
            timer.Start(); return false;
        }
    }
    internal void Delete(NoteWindow window) {
        if (!String.IsNullOrWhiteSpace(window.Data.Text) && !NoteDialog.Confirm(window,Loc.T("删除便签"),Loc.T("便签中的文字会被删除。"))) return;
        int index = Windows.IndexOf(window);
        Windows.Remove(window); Changed();
        if (!Save()) { Windows.Insert(index, window); Changed(); return; }
        window.Dispose();
    }
    internal void ShowAll() { foreach (NoteWindow window in Windows) { window.EnsureVisible(); window.Expand(); window.TopMost=true; } if (Windows.Count > 0) Windows[Windows.Count-1].Activate(); }
    void HideAll() { Save(); foreach (NoteWindow window in Windows) window.HideNote(); }
    void Quit() {
        if (exiting || !Save()) return;
        exiting = true;
        if(hotKey!=null) hotKey.Dispose(); timer.Dispose(); tray.Visible = false; tray.Icon.Dispose(); tray.Dispose();
        foreach (NoteWindow window in Windows) window.Dispose();
        ExitThread();
    }
}

// Vector toolbar icons stay crisp without depending on emoji fonts on Windows.
sealed class NoteIconButton : Button {
    readonly string icon;
    bool hovered, pressed;
    internal bool Selected;
    internal NoteIconButton(string kind) {
        icon=kind; FlatStyle=FlatStyle.Flat; FlatAppearance.BorderSize=0;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor,true);
        BackColor=Color.Transparent;
    }
    internal static System.Drawing.Drawing2D.GraphicsPath Rounded(RectangleF r,float radius) {
        var path=new System.Drawing.Drawing2D.GraphicsPath(); float d=Math.Min(radius*2,Math.Min(r.Width,r.Height));
        path.AddArc(r.Left,r.Top,d,d,180,90); path.AddArc(r.Right-d,r.Top,d,d,270,90);
        path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90); path.AddArc(r.Left,r.Bottom-d,d,d,90,90); path.CloseFigure(); return path;
    }
    protected override void OnMouseEnter(EventArgs e) { hovered=true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hovered=false; pressed=false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed=true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed=false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics;
        // Flat Button's transparent background can retain the previous frame.
        // Repaint an opaque surface before drawing antialiased icons or hover fills.
        g.Clear(Parent == null ? SystemColors.Control : Parent.BackColor);
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Color ink=icon=="close" && hovered ? Color.FromArgb(190,65,65) : ForeColor;
        using(var path=Rounded(new RectangleF(2,2,Width-4,Height-4),8)) {
            if(hovered || pressed || Selected) using(var b=new SolidBrush(Color.FromArgb(pressed?38:hovered?24:16,ink))) g.FillPath(b,path);
            if(Focused && ShowFocusCues) using(var p=new Pen(Color.FromArgb(140,ink))) g.DrawPath(p,path);
        }
        var state=g.Save(); float scale=g.DpiX/96F;
        int stroke=Math.Max(2,(int)Math.Round(1.6F*scale));
        Func<float,float> s=delegate(float value) { return (float)Math.Round(value*scale); };
        float align=stroke%2==0 ? 0 : .5F;
        g.TranslateTransform((int)(Width/2)+align,(int)(Height/2)+align);
        using(var p=new Pen(ink,stroke)) {
            p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round; p.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
            if(icon=="add") { g.DrawLine(p,s(-6),0,s(6),0); g.DrawLine(p,0,s(-6),0,s(6)); }
            else if(icon=="close") { g.DrawLine(p,s(-4),s(-4),s(4),s(4)); g.DrawLine(p,s(4),s(-4),s(-4),s(4)); }
            else if(icon=="bubble") { g.DrawEllipse(p,s(-6),s(-6),s(12),s(12)); using(var b=new SolidBrush(ink)) g.FillEllipse(b,s(-2),s(-2),s(4),s(4)); }
            else if(icon=="settings") {
                for(int i=0;i<3;i++) { float y=s(-5+i*5), x=s(i==1?3:-2); g.DrawLine(p,s(-7),y,s(7),y); using(var b=new SolidBrush(Parent.BackColor)) g.FillEllipse(b,x-s(2),y-s(2),s(4),s(4)); g.DrawEllipse(p,x-s(2),y-s(2),s(4),s(4)); }
            } else {
                g.RotateTransform(35);
                PointF[] points={new PointF(s(-3),s(-7)),new PointF(s(3),s(-7)),new PointF(s(3),s(-1)),new PointF(s(5),s(2)),new PointF(s(-5),s(2)),new PointF(s(-3),s(-1))};
                if(Selected) using(var b=new SolidBrush(ink)) g.FillPolygon(b,points); else g.DrawPolygon(p,points);
                g.DrawLine(p,0,s(2),0,s(8));
            }
        }
        g.Restore(state);
    }
}

// Framework RichTextBox uses the older RichEdit engine. Windows' modern Unicode
// engine provides better shaping and font fallback for multilingual notes.
sealed class NoteEditor : RichTextBox {
    [DllImport("user32.dll",EntryPoint="SendMessageW")] static extern IntPtr ScrollMessage(IntPtr window,int message,IntPtr w,IntPtr l);
    int wheelRemainder;
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern IntPtr LoadLibrary(string name);
    static readonly IntPtr modernRichEdit = LoadLibrary("Msftedit.dll");
    protected override CreateParams CreateParams {
        get { var parameters=base.CreateParams; if(modernRichEdit!=IntPtr.Zero) parameters.ClassName="RICHEDIT50W"; return parameters; }
    }
    protected override void WndProc(ref Message message) {
        if(message.Msg==0x20A && ScrollBars==RichTextBoxScrollBars.None && (message.WParam.ToInt64()&8)==0) {
            wheelRemainder+=(short)((message.WParam.ToInt64()>>16)&0xFFFF);
            int notches=wheelRemainder/120; wheelRemainder%=120;
            int lines=SystemInformation.MouseWheelScrollLines;
            if(lines<0) lines=Math.Max(1,ClientSize.Height/Math.Max(1,Font.Height)-1);
            if(notches!=0 && lines!=0) ScrollMessage(Handle,0xB6,IntPtr.Zero,(IntPtr)(-notches*lines));
            message.Result=IntPtr.Zero; return;
        }
        base.WndProc(ref message);
    }
    internal void ApplyScriptFonts(Func<string,float,FontStyle,Font> font) {
        var elements=System.Globalization.StringInfo.GetTextElementEnumerator(Text);
        while(elements.MoveNext()) {
            string element=elements.GetTextElement();
            // Input methods can briefly expose an incomplete surrogate while editing.
            if(Char.IsSurrogate(element[0]) && !(element.Length>1 && Char.IsSurrogatePair(element,0))) continue;
            int code=Char.ConvertToUtf32(element,0);
            string family=null;
            if ((code>=0x1F000 && code<=0x1FAFF) || (code>=0x2600 && code<=0x27BF) || code==0xFE0F) family="Segoe UI Emoji";
            else if ((code>=0x1100 && code<=0x11FF) || (code>=0x3130 && code<=0x318F) || (code>=0xAC00 && code<=0xD7AF)) family="Malgun Gothic";
            else if (code>=0x3040 && code<=0x30FF) family="Yu Gothic UI";
            if(family==null) continue;
            Select(elements.ElementIndex,element.Length);
            Font current=SelectionFont ?? Font;
            SelectionFont=font(family,current.Size,current.Style);
        }
    }
}

class NoteWindow : DpiWindow {
    internal readonly NoteData Data;
    internal readonly NotesApp app;
    internal WindowFollower follower;
    System.Windows.Forms.Timer motionTimer;
    internal bool FollowSuspended, FollowingHidden;
    EdgeTabWindow edgeTab;
    System.Windows.Forms.Timer edgeTimer;
    bool edgeHidden, edgeApplying, edgeMoving, edgeEditing, edgeHoverReveal;
    DateTime? edgeOutsideSince;
    Rectangle lastEdgeArea;
    protected override bool ShowWithoutActivation { get { return edgeHoverReveal; } }
    BubbleWindow bubble;
    Button pinButton;
    internal bool IsMaterial { get { return Data.Style=="engraving" || Data.Style=="rain" || Data.Style=="frost" || Data.Style=="bubble"; } }
    internal Color NoteColor { get {
        if(Data.Style=="pixel") return Color.FromArgb(14,17,28);
        if(Data.Style=="frost") return Color.FromArgb(245,244,241);
        if(IsMaterial) return NoteMaterial.SurfaceColor(Data.Style,FrostInk);
        return Data.CustomColorArgb==0 ? NotesApp.Colors[Math.Max(0,Math.Min(3,Data.ColorIndex))] : Color.FromArgb(Data.CustomColorArgb);
    } }
    internal Color DotInk { get { return Data.DotColorArgb == 0 ? NotesApp.DotColors[0] : Color.FromArgb(Data.DotColorArgb); } }
    internal Color FrostInk { get { return Data.FrostColorArgb == 0 ? NotesApp.FrostColors[Data.Style=="engraving"?5:Data.Style=="rain"?1:Data.Style=="bubble"?4:0] : Color.FromArgb(Data.FrostColorArgb); } }
    readonly RichTextBox editor;
    bool formatting;
    readonly Dictionary<string,Font> textFonts=new Dictionary<string,Font>();
    Font TextFont(string family,float size,FontStyle style=FontStyle.Regular) {
        size*=WindowScale/UiMetrics.Scale;
        string key=family+"/"+size.ToString(System.Globalization.CultureInfo.InvariantCulture)+"/"+(int)style;
        Font font; if(!textFonts.TryGetValue(key,out font)) { font=new Font(family,size,style); textFonts.Add(key,font); }
        return font;
    }
    readonly Panel header, footer, body;
    readonly Label title, status, grip;
    readonly ContextMenuStrip menu;
    readonly ContextMenuStrip appearanceMenu;
    readonly ToolTip tips = new ToolTip();
    bool ready;
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
    internal NoteWindow(NotesApp owner, NoteData data) {
        app = owner; Data = data; if(Data.Style=="bubble") { Data.Style="classic"; Data.ColorIndex=2; } if(Data.Style=="engraving" || Data.Style=="feather") { Data.Style="classic"; Data.ColorIndex=0; } if(Data.Style=="frost") { Data.Style="classic"; Data.ColorIndex=0; } if (Data.Style == "minimal") { Data.Style="classic"; Data.ColorIndex=1; } if (Data.Style == "feather") Data.Style = "engraving";
        try { Icon=new Icon(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","Sticky.ico")); } catch { }
        if(Data.EdgeDock!="top" && Data.EdgeDock!="bottom" && Data.EdgeDock!="left" && Data.EdgeDock!="right") Data.EdgeDock=null;
        Text = "Sticky"; FormBorderStyle = FormBorderStyle.None;
        AutoScaleMode=AutoScaleMode.None;
        StartPosition = FormStartPosition.Manual; MinimumSize = new Size(UiMetrics.Px(this,320),UiMetrics.Px(this,180));
        Bounds = new Rectangle(data.X, data.Y, Math.Max(MinimumSize.Width,data.Width), Math.Max(MinimumSize.Height,data.Height));
        ShowInTaskbar = false; Font = new Font("Microsoft YaHei UI", 10F);
        Padding = new Padding(UiMetrics.Px(this,6)); KeyPreview = true; DoubleBuffered = true;
        header = new BufferedPanel { Dock = DockStyle.Top, Height = UiMetrics.Px(this,36), Padding = UiMetrics.Insets(this,8,4,8,4) };
        title = new Label { Text = "", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = TextFont("Microsoft YaHei UI", 8F) };
        Button add = Button("＋", 34); add.Click += delegate { app.Create(null); };
        pinButton = Button("📌", 34); pinButton.Click += delegate { Data.Pinned = !Data.Pinned; RefreshStyle(); app.Changed(); };
        Button ball = Button("◈", 30); ball.Click += delegate { Collapse(); };
        tips.SetToolTip(ball, Loc.T("缩成悬浮球"));
        Button more = Button("···", 34);
        Button close = Button("×", 30); close.Click += delegate { app.Save(); HideNote(); };
        header.Controls.Add(title); header.Controls.Add(add); header.Controls.Add(ball); header.Controls.Add(pinButton); header.Controls.Add(more); header.Controls.Add(close);
        add.Dock = more.Dock = DockStyle.Left;
        header.Controls.SetChildIndex(add, 5);
        header.Controls.SetChildIndex(more, 4);
        header.Controls.SetChildIndex(close, 3);
        header.Controls.SetChildIndex(ball, 2);
        header.Controls.SetChildIndex(pinButton, 1);
        title.BackColor = Color.Transparent;
        tips.SetToolTip(add, Loc.T("新建便签    Ctrl+N")); add.AccessibleName = Loc.T("新建便签");
        tips.SetToolTip(more, Loc.T("外观")); more.AccessibleName = Loc.T("外观");
        tips.SetToolTip(close, Loc.T("关闭便签（保留内容）")); close.AccessibleName = Loc.T("关闭便签（保留内容）");
        ball.AccessibleName = Loc.T("缩成悬浮球");
        footer = new BufferedPanel { Dock = DockStyle.Bottom, Height = UiMetrics.Px(this,22), Padding = UiMetrics.Insets(this,16,0,8,0) };
        status = new Label { Dock = DockStyle.Fill, AutoEllipsis=true, Text = Loc.T("自动保存"), ForeColor = Color.FromArgb(115,108,83), Font = new Font("Microsoft YaHei UI", 8F), TextAlign = ContentAlignment.MiddleLeft };
        grip = new Label { Dock = DockStyle.Right, Width = 20, Text = "", Cursor = Cursors.SizeNWSE };
        grip.Paint += delegate(object sender, PaintEventArgs e) {
            using (Pen pen = new Pen(grip.ForeColor, 1)) {
                for (int i=0;i<3;i++) e.Graphics.DrawLine(pen, grip.Width-6-i*4, grip.Height-7, grip.Width-6, grip.Height-7-i*4);
            }
        };
        footer.Controls.Add(status); footer.Controls.Add(grip);
        body = new BufferedPanel { Dock = DockStyle.Fill, Padding = new Padding(20,12,20,12) };
        editor = new NoteEditor { Multiline = true, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill, AcceptsTab = true, DetectUrls = false, ScrollBars = RichTextBoxScrollBars.None, Font = TextFont("Microsoft YaHei UI", 12F), ForeColor = Color.FromArgb(53,51,43), Text = data.Text ?? "", MaxLength = 0 };
        body.Controls.Add(editor); Controls.Add(body); Controls.Add(footer); Controls.Add(header);
        menu = new ContextMenuStrip { ShowImageMargin=false, ShowItemToolTips=true, Font=TextFont("Microsoft YaHei UI",9F) };
        appearanceMenu = new ContextMenuStrip { ShowImageMargin=false, Font=TextFont("Microsoft YaHei UI",9F) };
        var docking=new ToolStripMenuItem(Loc.T("吸附与跟随")); menu.Items.Add(docking);
        var screenAuto=new ToolStripMenuItem(Loc.T("拖到屏幕边缘时吸附")) { CheckOnClick=true, Checked=Data.AutoScreenDock };
        var windowAuto=new ToolStripMenuItem(Loc.T("拖到窗口边缘时吸附")) { CheckOnClick=true, Checked=Data.AutoWindowDock };
        screenAuto.Click+=delegate { Data.AutoScreenDock=screenAuto.Checked; if(!Data.AutoScreenDock) DetachEdge(); app.Changed(); };
        windowAuto.Click+=delegate { Data.AutoWindowDock=windowAuto.Checked; if(!Data.AutoWindowDock && autoAttached) UnbindWindow(); app.Changed(); };
        docking.DropDownItems.Add(screenAuto); docking.DropDownItems.Add(windowAuto);
        docking.DropDownItems.Add(new ToolStripSeparator());
        docking.DropDownItems.Add(Loc.T("取消贴边吸附"),null,delegate { DetachEdge(); });
        docking.DropDownItems.Add(new ToolStripSeparator());
        var fixedWindow=docking.DropDownItems.Add(Loc.T("跟随这个窗口…"),null,delegate { BeginFollow(false); });
        fixedWindow.ToolTipText=Loc.T("仅跟随选中的窗口；切换到同一应用的其他窗口时隐藏。");
        docking.DropDownItems.Add(Loc.T("取消窗口跟随"),null,delegate { UnbindWindow(); });
        ToolStripMenuItem locked = new ToolStripMenuItem(Loc.T("锁定位置与大小"));
        locked.Click += delegate { Data.Locked = !Data.Locked; RefreshStyle(); app.Changed(); };
        menu.Items.Add(locked);
        var appearancePanel=new AppearancePanel(this);
        var appearanceHost=new ToolStripControlHost(appearancePanel) { Margin=Padding.Empty, Padding=Padding.Empty, AutoSize=false, Size=appearancePanel.Size };
        appearanceMenu.Padding=Padding.Empty;
        appearanceMenu.Items.Add(appearanceHost);
        appearanceMenu.Opening+=delegate { appearancePanel.RefreshChoices(); };
        appearanceMenu.Closing+=delegate(object sender,ToolStripDropDownClosingEventArgs e) { if(e.CloseReason==ToolStripDropDownCloseReason.ItemClicked) e.Cancel=true; };
        menu.Items.Add(Loc.T("快捷键与 Markdown"), null, delegate {
            NoteDialog.Information(this,Loc.T("快捷键与 Markdown"),Loc.T("Ctrl + / -：放大 / 缩小字号\nCtrl+0：恢复字号\nCtrl+1…6：标题级别，再按取消\nCtrl+B / Ctrl+I：粗体 / 斜体\n\n支持 # 至 ###### 标题、**粗体**、*斜体* 和 `代码`，保留 Markdown 标记。"));
        });
        menu.Items.Add(Loc.T("显示所有便签"), null, delegate { app.ShowAll(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Loc.T("删除这张便签…"), null, delegate { app.Delete(this); });
        menu.Items.Add(Loc.Menu(app.Save));
        System.ComponentModel.CancelEventHandler refreshMenus = delegate {
            locked.Checked = Data.Locked;
            float scale=WindowScale;
            menu.Padding=new Padding((int)Math.Round(5*scale));
            ScaleMenuItems(menu.Items,scale);
        };
        menu.Opening += refreshMenus;
        MenuDesign.Apply(menu); MenuDesign.Apply(appearanceMenu);
        header.Paint += delegate(object sender, PaintEventArgs e) {
            // A quiet toolbar keeps the controls readable across all materials.
        };
        body.Paint += delegate(object sender, PaintEventArgs e) {
            if (Data.Style == "pixel") Halftone.Draw(e.Graphics, body.ClientRectangle, DotInk);
            else if (IsMaterial) NoteMaterial.Draw(e.Graphics,body.ClientRectangle,Data.Style,FrostInk);
        };
        footer.Paint += delegate(object sender, PaintEventArgs e) {
            // Match the toolbar instead of restarting the texture in every panel.
        };
        editor.ContextMenuStrip = menu;
        title.ContextMenuStrip = header.ContextMenuStrip = menu;
        more.Click += delegate { appearanceMenu.Show(more, new Point(0, more.Height)); };
        title.MouseDown += Drag; header.MouseDown += Drag;
        title.MouseMove += DragMove; header.MouseMove += DragMove;
        title.MouseUp += DragEnd; header.MouseUp += DragEnd;
        grip.MouseDown += delegate(object sender, MouseEventArgs e) { if (!Data.Locked && e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)17, IntPtr.Zero); } };
        editor.TextChanged += delegate { if (formatting) return; edgeEditing=ready; Data.Text = editor.Text; RenderMarkdown(); app.Changed(); };
        LocationChanged += delegate { CaptureBounds(); }; SizeChanged += delegate { UpdateWindowShape(); CaptureBounds(); };
        Deactivate += delegate { edgeEditing=false; TopMost=Data.Pinned; app.Save(); };
        Shown += delegate { if(Data.EdgeDock!=null && !Data.Collapsed) StartEdgeDock(); };
        FormClosing += delegate(object sender, FormClosingEventArgs e) { app.Save(); if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; HideNote(); } };
        KeyDown += delegate(object sender, KeyEventArgs e) {
            edgeEditing=true;
            if (e.Control && (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add || e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract || e.KeyCode == Keys.D0)) {
                Data.FontSize = e.KeyCode == Keys.D0 ? 12 : Math.Max(8,Math.Min(28,Data.FontSize + ((e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract) ? -1 : 1)));
                RenderMarkdown(); app.Changed(); e.SuppressKeyPress = true; return;
            }
            if (e.Control && (int)e.KeyCode >= (int)Keys.D1 && (int)e.KeyCode <= (int)Keys.D6) { ToggleHeading((int)e.KeyCode-(int)Keys.D0); e.SuppressKeyPress = true; return; }
            if (e.Control && (e.KeyCode == Keys.B || e.KeyCode == Keys.I)) { WrapSelection(e.KeyCode == Keys.B ? "**" : "*"); e.SuppressKeyPress = true; return; }
            if (e.Control && e.KeyCode == Keys.N) { app.Create(null); e.SuppressKeyPress = true; }
            if (e.Control && e.KeyCode == Keys.S) { app.Save(); e.SuppressKeyPress = true; }
        };
        EnsureVisible(); RefreshStyle(); ready = true; CaptureBounds();
    }
    Button Button(string text, int width) {
        string icon = text == "＋" ? "add" : text == "📌" ? "pin" : text == "◈" ? "bubble" : text == "×" ? "close" : "settings";
        return new NoteIconButton(icon) { Dock = DockStyle.Right, Width = UiMetrics.Px(this,30), TabStop = true, Cursor = Cursors.Hand };
    }
    bool liveResize;
    Size shapedSize;
    internal double SavedOpacity { get { return Double.IsNaN(Data.Opacity) || Double.IsInfinity(Data.Opacity) ? 1.0 : Math.Max(.3,Math.Min(1,Data.Opacity)); } }
    internal void ApplyOpacity() { double value=SavedOpacity; if(Math.Abs(Opacity-value)>.001) Opacity=value; }
    protected override CreateParams CreateParams { get { var p=base.CreateParams; p.ExStyle|=0x02000000; return p; } }
    internal void BeginLiveResize() { if(liveResize) return; liveResize=true; var old=Region; Region=null; if(old!=null) old.Dispose(); }
    internal void EndLiveResize() { liveResize=false; shapedSize=Size.Empty; UpdateWindowShape(); }
    void UpdateWindowShape() {
        if(liveResize || shapedSize==ClientSize) return;
        shapedSize=ClientSize;
        if (ClientSize.Width < 2 || ClientSize.Height < 2) return;
        using (var path = NoteIconButton.Rounded(new RectangleF(0,0,Width,Height), Data.Style == "bubble" ? 24 : 16)) {
            Region old = Region; Region = new Region(path); if (old != null) old.Dispose();
        }
        Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var path = NoteIconButton.Rounded(new RectangleF(.5F,.5F,Width-1,Height-1), Data.Style == "bubble" ? 24 : 16))
        using (var pen = new Pen(Color.FromArgb(45, ForeColor))) e.Graphics.DrawPath(pen,path);
    }
    Point dragStart, dragOrigin;
    void Drag(object sender, MouseEventArgs e) {
        if (Data.Locked || e.Button != MouseButtons.Left) return;
        if(autoAttached) UnbindWindow();
        edgeMoving=true; edgeEditing=false; dragStart=Cursor.Position; dragOrigin=Location; ((Control)sender).Capture=true;
    }
    void DragMove(object sender, MouseEventArgs e) {
        if (!edgeMoving || Data.Locked) return;
        Point p=Cursor.Position; Location=new Point(dragOrigin.X+p.X-dragStart.X,dragOrigin.Y+p.Y-dragStart.Y);
    }
    void DragEnd(object sender, MouseEventArgs e) {
        if (!edgeMoving) return; edgeMoving=false; ((Control)sender).Capture=false; FinishEdgeDrag();
    }
    void CaptureBounds() { if (!ready || motionOrigin.HasValue) return; Data.X = Left; Data.Y = Top; Data.Width = Width; Data.Height = Height; app.Changed(); }
    internal void EnsureVisible() {
        Rectangle area = Screen.FromRectangle(Bounds).WorkingArea;
        Size = new Size(Math.Min(Width,area.Width), Math.Min(Height,area.Height));
        Location = new Point(Math.Max(area.Left, Math.Min(Left,area.Right-Width)), Math.Max(area.Top, Math.Min(Top,area.Bottom-Height)));
    }
    static void ScaleMenuItems(ToolStripItemCollection items,float scale) {
        foreach(ToolStripItem item in items) {
            item.Padding=new Padding((int)Math.Round(10*scale),(int)Math.Round(7*scale),(int)Math.Round(10*scale),(int)Math.Round(7*scale));
            var sub=item as ToolStripMenuItem; if(sub!=null) ScaleMenuItems(sub.DropDownItems,scale);
        }
    }
    protected override void OnWindowDpiChanged(float ratio) {
        if(!ready) return;
        CancelFade();
        menu.Close(); appearanceMenu.Close();
        var host=(ToolStripControlHost)appearanceMenu.Items[0];
        host.Control.Scale(new SizeF(ratio,ratio)); ScaleFonts(host.Control,ratio); host.Size=host.Control.Size;
        menu.Font=TextFont("Microsoft YaHei UI",9F); appearanceMenu.Font=menu.Font;
        if(edgeMoving) { dragStart=Cursor.Position; dragOrigin=Location; }
        RefreshStyle();
        if(Data.EdgeDock!=null) PositionEdge();
        if(follower!=null) follower.UpdateOffset();
        CaptureBounds();
    }
    internal Color SelectedColor { get { return Data.Style=="pixel"?DotInk:IsMaterial?FrostInk:NoteColor; } }
    internal void ApplyCustomColor(Color color) {
        if(Data.Style=="pixel") Data.DotColorArgb=color.ToArgb(); else if(IsMaterial) Data.FrostColorArgb=color.ToArgb(); else Data.CustomColorArgb=color.ToArgb();
        RefreshStyle(); app.Changed();
    }
    internal void OpenColorPicker() {
        appearanceMenu.Close();
        using(var picker=new ColorPickerDialog(SelectedColor)) { if(picker.ShowDialog(this)==DialogResult.OK) ApplyCustomColor(picker.SelectedColor); }
    }
    internal void RefreshStyle() {
        ApplyOpacity();
        Color color = NoteColor;
        Color ink = Data.Style == "pixel" ? Color.FromArgb(186,191,255) : Data.Style == "frost" ? Color.FromArgb(26,59,46) : Color.FromArgb(53,51,43);
        BackColor = color; editor.BackColor = color;
        header.BackColor = body.BackColor = footer.BackColor = color;
        ForeColor = editor.ForeColor = title.ForeColor = status.ForeColor = grip.ForeColor = ink;
        foreach (Control control in header.Controls) control.ForeColor = ink;
        status.ForeColor = grip.ForeColor = title.ForeColor = Color.FromArgb((ink.R+color.R)/2,(ink.G+color.G)/2,(ink.B+color.B)/2);
        editor.Font = TextFont(Data.Style == "pixel" ? "Consolas" : "Microsoft YaHei UI", Math.Max(8,Math.Min(28,Data.FontSize)));
        Padding = new Padding(UiMetrics.Px(this,6)); UpdateWindowShape();
        if (bubble != null) { bubble.TopMost = true; bubble.Invalidate(); }
        body.Padding = UiMetrics.Insets(this,16,8,16,10);
        body.Invalidate(); footer.Invalidate(); header.Invalidate();
        ((NoteIconButton)pinButton).Selected = Data.Pinned; pinButton.Invalidate(); pinButton.AccessibleName = Data.Pinned ? Loc.T("取消置顶") : Loc.T("始终置顶"); tips.SetToolTip(pinButton, Data.Pinned ? Loc.T("已置顶 · 点击取消") : Loc.T("未置顶 · 点击置顶"));
        TopMost = Data.Pinned; RenderMarkdown();
        title.Text = Data.Locked ? Loc.T("Sticky · 锁定") : "";
        title.Cursor = header.Cursor = Data.Locked ? Cursors.Default : Cursors.SizeAll;
        grip.Visible = !Data.Locked;
    }
    [DllImport("user32.dll", EntryPoint="SendMessageW")] static extern IntPtr SendPoint(IntPtr handle,int message,IntPtr w,ref Point point);
    void RenderMarkdown() {
        if (formatting || editor.IsDisposed) return;
        formatting = true;
        int start=editor.SelectionStart, length=editor.SelectionLength;
        Point scroll = Point.Empty;
        if (editor.IsHandleCreated) { SendPoint(editor.Handle,0x4DD,IntPtr.Zero,ref scroll); SendMessage(editor.Handle,0xB,IntPtr.Zero,IntPtr.Zero); }
        float size = Math.Max(8,Math.Min(28,Data.FontSize));
        string family = Data.Style == "pixel" ? "Consolas" : "Microsoft YaHei UI";
        try {
            editor.SelectAll();
            editor.SelectionFont = TextFont(family,size);
            editor.SelectionColor = Data.Style == "pixel" ? Color.FromArgb(222,223,255) : Data.Style == "frost" ? Color.FromArgb(26,59,46) : Color.FromArgb(53,51,43);
            float[] scales = { 1.8F,1.5F,1.3F,1.18F,1.08F,1F };
            foreach (Match match in Regex.Matches(editor.Text,@"(?m)^(#{1,6})[ \t]+[^\r\n]*")) {
                editor.Select(match.Index,match.Length);
                editor.SelectionFont = TextFont(family,size*scales[match.Groups[1].Length-1],FontStyle.Bold);
            }
            string[] patterns = { @"\*\*[^*\n]+\*\*", @"(?<!\*)\*[^*\n]+\*(?!\*)", @"`[^`\n]+`" };
            for (int i=0;i<patterns.Length;i++) foreach (Match match in Regex.Matches(editor.Text,patterns[i])) {
                editor.Select(match.Index,match.Length);
                editor.SelectionFont = TextFont(i==2 ? "Consolas" : family,size,i==0 ? FontStyle.Bold : i==1 ? FontStyle.Italic : FontStyle.Regular);
            }
            ((NoteEditor)editor).ApplyScriptFonts(TextFont);
        } finally {
            editor.Select(Math.Min(start,editor.TextLength),Math.Min(length,Math.Max(0,editor.TextLength-start)));
            if (editor.IsHandleCreated) { SendPoint(editor.Handle,0x4DE,IntPtr.Zero,ref scroll); SendMessage(editor.Handle,0xB,(IntPtr)1,IntPtr.Zero); editor.Invalidate(); }
            formatting = false;
        }
    }
    void ToggleHeading(int level) {
        int start=editor.SelectionStart;
        int lineStart=start == 0 ? -1 : editor.Text.LastIndexOf('\n',start-1); lineStart=lineStart<0?0:lineStart+1;
        string tail=editor.Text.Substring(lineStart);
        Match existing=Regex.Match(tail,@"^#{1,6}[ \t]+");
        string prefix=new string('#',level)+" ";
        editor.Select(lineStart,existing.Length); editor.SelectedText=existing.Value==prefix?"":prefix;
    }
    void WrapSelection(string marker) {
        int start=editor.SelectionStart,length=editor.SelectionLength;
        string selected=editor.SelectedText;
        bool unwrap=start>=marker.Length && start+length+marker.Length<=editor.TextLength && editor.Text.Substring(start-marker.Length,marker.Length)==marker && editor.Text.Substring(start+length,marker.Length)==marker;
        if (unwrap) editor.Select(start-marker.Length,length+marker.Length*2);
        editor.SelectedText=unwrap?selected:marker+selected+marker;
        editor.Select(unwrap?start-marker.Length:start+marker.Length,length);
    }
    internal void Collapse() {
        FollowSuspended=true;
        StopEdgeDock(); Data.Collapsed = true;
        if (bubble == null) bubble = new BubbleWindow(this);
        bubble.TopMost = true; bubble.EnsureVisible(); Hide(); bubble.Show(); bubble.BringToFront(); app.Changed();
    }
    internal void Expand() { FollowSuspended=false; if (bubble != null) bubble.Hide(); Data.Collapsed = false; edgeHidden=false; if(edgeTab!=null) edgeTab.Hide(); EnsureVisible(); Show(); Activate(); if(Data.EdgeDock!=null) StartEdgeDock(); app.Changed(); }
    internal void HideNote() { FollowSuspended=true; StopEdgeDock(); if (bubble != null) bubble.Hide(); Hide(); }
    protected override void WndProc(ref Message m) {
        if (Data != null && Data.Locked && m.Msg == 0x112) {
            long command = m.WParam.ToInt64() & 0xFFF0;
            if (command == 0xF010 || command == 0xF000) return;
        }
        if(m.Msg==0x231) { edgeMoving=true; edgeEditing=false; }
        if(m.Msg==0x214 && Data!=null && !Data.Locked) BeginLiveResize();
        base.WndProc(ref m);
        if(m.Msg==0x84 && Data!=null && !Data.Locked) {
            long packed=m.LParam.ToInt64(); Point point=PointToClient(new Point((short)(packed&0xFFFF),(short)((packed>>16)&0xFFFF)));
            int hit=ResizeHitTest(point); if(hit!=1) m.Result=(IntPtr)hit;
        }
        if(m.Msg==0x232) { EndLiveResize(); edgeMoving=false; FinishEdgeDrag(); }
    }
    internal int ResizeHitTest(Point point) {
        if(Data.Locked || !ClientRectangle.Contains(point)) return 1;
        int edge=UiMetrics.Px(this,6),corner=UiMetrics.Px(this,20);
        bool left=point.X<edge,right=point.X>=ClientSize.Width-edge,top=point.Y<edge,bottom=point.Y>=ClientSize.Height-edge;
        if((left && point.Y<corner) || (top && point.X<corner)) return 13;
        if((right && point.Y<corner) || (top && point.X>=ClientSize.Width-corner)) return 14;
        if((left && point.Y>=ClientSize.Height-corner) || (bottom && point.X<corner)) return 16;
        if((right && point.Y>=ClientSize.Height-corner) || (bottom && point.X>=ClientSize.Width-corner)) return 17;
        return left?10:right?11:top?12:bottom?15:1;
    }
    internal static string NearestEdge(Rectangle r,Rectangle area,int threshold=18) {
        int top=Math.Abs(area.Top-r.Top),bottom=Math.Abs(area.Bottom-r.Bottom),left=Math.Abs(area.Left-r.Left),right=Math.Abs(area.Right-r.Right);
        int nearest=Math.Min(Math.Min(top,bottom),Math.Min(left,right)); if(nearest>threshold) return null;
        return nearest==top?"top":nearest==bottom?"bottom":nearest==left?"left":"right";
    }
    void FinishEdgeDrag() {
        if(!ready || Data.Locked) return;
        if(follower!=null) { follower.UpdateOffset(); return; }
        Data.EdgeDock=Data.AutoScreenDock ? NearestEdge(Bounds,Screen.FromRectangle(Bounds).WorkingArea,UiMetrics.Px(this,18)) : null;
        if(Data.EdgeDock!=null) StartEdgeDock(); else { StopEdgeDock(); TopMost=Data.Pinned; }
        if(Data.EdgeDock==null && Data.AutoWindowDock) {
            IntPtr target; Rectangle snapped;
            if(WindowFollower.FindSnap(Bounds,out target,out snapped)) {
                var follow=new WindowFollower(this,false);
                if(follow.Attach(target)) { Location=snapped.Location; follower=follow; follow.UpdateOffset(); autoAttached=true; FollowSuspended=false; }
                else follow.Dispose();
            }
        }
        CaptureBounds(); app.Changed();
    }
    void PositionEdge() {
        if(edgeApplying || Data.EdgeDock==null) return;
        edgeApplying=true;
        try {
            Rectangle area=Screen.FromRectangle(Bounds).WorkingArea; lastEdgeArea=area;
            Size=new Size(Math.Min(Width,area.Width),Math.Min(Height,area.Height));
            int x=Math.Max(area.Left,Math.Min(Left,area.Right-Width)),y=Math.Max(area.Top,Math.Min(Top,area.Bottom-Height));
            if(Data.EdgeDock=="top") y=area.Top; else if(Data.EdgeDock=="bottom") y=area.Bottom-Height; else if(Data.EdgeDock=="left") x=area.Left; else x=area.Right-Width;
            Location=new Point(x,y);
            if(edgeTab==null) edgeTab=new EdgeTabWindow(this);
            edgeTab.SetTabBounds(Data.EdgeDock=="top" || Data.EdgeDock=="bottom" ? new Rectangle(Left+Width/2-UiMetrics.Px(this,20),Data.EdgeDock=="top"?area.Top:area.Bottom-UiMetrics.Px(this,6),UiMetrics.Px(this,40),UiMetrics.Px(this,6)) : new Rectangle(Data.EdgeDock=="left"?area.Left:area.Right-UiMetrics.Px(this,6),Top+Height/2-UiMetrics.Px(this,20),UiMetrics.Px(this,6),UiMetrics.Px(this,40)));
        } finally { edgeApplying=false; }
    }
    Point? motionOrigin;
    void CancelFade() { if(motionTimer!=null) { motionTimer.Stop(); motionTimer.Dispose(); motionTimer=null; } if(motionOrigin.HasValue) { Location=motionOrigin.Value; motionOrigin=null; } ApplyOpacity(); }
    void Fade(bool show,Action finished,bool docking=false) {
        CancelFade();
        if(!SystemInformation.IsMenuAnimationEnabled) { if(show) Show(); if(finished!=null) finished(); return; }
        Point origin=Location; motionOrigin=origin;
        int distance=docking ? -18 : (Data.EdgeDock=="top" || Data.EdgeDock=="bottom" ? Height:Width)+12;
        int dx=Data.EdgeDock=="left" ? -distance : Data.EdgeDock=="right" ? distance : 0;
        int dy=Data.EdgeDock=="top" ? -distance : Data.EdgeDock=="bottom" ? distance : 0;
        if(show) { Location=new Point(origin.X+dx,origin.Y+dy); ApplyOpacity(); Show(); }
        var clock=System.Diagnostics.Stopwatch.StartNew();
        motionTimer=new System.Windows.Forms.Timer { Interval=16 };
        motionTimer.Tick+=delegate {
            double t=Math.Min(1,clock.Elapsed.TotalMilliseconds/(show ? (docking ? 460:300):360));
            double progress=show ? (docking ? (t>=1 ? 0:Math.Max(-12.0/Math.Max(1,Math.Abs(distance)),Math.Exp(-7*t)*Math.Cos(10*t))) : Math.Pow(1-t,3)) : t*t*(3-2*t);
            Location=new Point(origin.X+(int)(dx*progress),origin.Y+(int)(dy*progress));
            ApplyOpacity();
            if(t>=1) { motionTimer.Stop(); motionTimer.Dispose(); motionTimer=null; if(finished!=null) finished(); Location=origin; motionOrigin=null; ApplyOpacity(); }
        }; motionTimer.Start();
    }
    void BeginFollow(bool appMode) {
        if(Data.Locked) return;
        UnbindWindow(); DetachEdge(); FollowSuspended=false;
        follower=new WindowFollower(this,appMode);
        status.Text=Loc.T("请在 10 秒内切换到目标窗口"); Activate();
    }
    bool autoAttached;
    internal void UnbindWindow() {
        autoAttached=false;
        if(follower!=null) follower.Dispose(); follower=null;
        status.Text=Loc.T("自动保存"); TopMost=Data.Pinned;
        if(FollowingHidden && !FollowSuspended) { edgeHoverReveal=true; Show(); edgeHoverReveal=false; }
        FollowingHidden=false;
    }
    internal void FollowStatus(string text) { status.Text=text; }
    internal void FollowMove(Rectangle rect,Point offset) {
        if(!edgeMoving) Location=new Point(rect.Right+offset.X-Width,rect.Top+offset.Y);
        TopMost=true;
        if(FollowingHidden) { edgeHoverReveal=true; Show(); edgeHoverReveal=false; FollowingHidden=false; }
    }
    internal void DockTo(string edge) {
        if(Data.Locked || (edge!="top" && edge!="bottom" && edge!="left" && edge!="right")) return;
        UnbindWindow(); Data.EdgeDock=edge; edgeEditing=false; StartEdgeDock(); app.Changed();
    }
    void StartEdgeDock() {
        CancelFade(); PositionEdge(); if(Visible) Fade(true,null,true); edgeOutsideSince=null;
        if(edgeTimer==null) { edgeTimer=new System.Windows.Forms.Timer { Interval=120 }; edgeTimer.Tick+=delegate { EdgeTick(); }; }
        edgeTimer.Start();
    }
    void StopEdgeDock() { CancelFade(); if(edgeTimer!=null) edgeTimer.Stop(); if(edgeTab!=null) edgeTab.Hide(); edgeHidden=false; edgeOutsideSince=null; }
    void EdgeTick() {
        if(Data.EdgeDock==null || Data.Collapsed || edgeMoving || (motionTimer!=null && motionTimer.Enabled)) return;
        if(Screen.FromRectangle(Bounds).WorkingArea!=lastEdgeArea) PositionEdge();
        Point point=Cursor.Position;
        if(edgeHidden) { if(edgeTab!=null && edgeTab.Visible && edgeTab.Bounds.Contains(point)) RevealEdge(); return; }
        if(!Visible) return;
        if(Bounds.Contains(point) || Control.MouseButtons!=MouseButtons.None || (edgeEditing && ContainsFocus) || menu.Visible || appearanceMenu.Visible || (editor.ContextMenuStrip!=null && editor.ContextMenuStrip.Visible) || (ActiveForm!=null && ActiveForm!=this)) { edgeOutsideSince=null; return; }
        if(!edgeOutsideSince.HasValue) edgeOutsideSince=DateTime.UtcNow;
        if((DateTime.UtcNow-edgeOutsideSince.Value).TotalMilliseconds>=650) { PositionEdge(); edgeHidden=true; Fade(false,delegate { Hide(); edgeTab.Show(); }); edgeOutsideSince=null; }
    }
    internal void RevealEdge() {
        if(Data.EdgeDock==null) return;
        edgeHidden=false; if(edgeTab!=null) edgeTab.Hide(); edgeEditing=false; edgeOutsideSince=null;
        edgeHoverReveal=true; TopMost=true; Fade(true,null); edgeHoverReveal=false; BringToFront();
    }
    internal void DetachEdge() { bool hidden=edgeHidden; Data.EdgeDock=null; StopEdgeDock(); TopMost=Data.Pinned; if(hidden) { Show(); Activate(); } app.Changed(); }
    protected override void Dispose(bool disposing) { if (disposing) { if(follower!=null) follower.Dispose(); if(motionTimer!=null) motionTimer.Dispose(); if(edgeTimer!=null) edgeTimer.Dispose(); if(edgeTab!=null) edgeTab.Dispose(); if (menu != null) menu.Dispose(); if (appearanceMenu != null) appearanceMenu.Dispose(); if (editor != null && editor.ContextMenuStrip != null && editor.ContextMenuStrip != menu) editor.ContextMenuStrip.Dispose(); tips.Dispose(); if (bubble != null) bubble.Dispose(); } base.Dispose(disposing); if(disposing) { foreach(Font font in textFonts.Values) font.Dispose(); textFonts.Clear(); } }
}


class EdgeTabWindow:Form {
    protected override bool ShowWithoutActivation { get { return true; } }
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    internal EdgeTabWindow(NoteWindow note) {
        FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; TopMost=true; StartPosition=FormStartPosition.Manual;
        MinimumSize=new Size(1,1); AutoScaleMode=AutoScaleMode.None;
        BackColor=Color.FromArgb(102,114,130); AccessibleName=Loc.T("展开贴边便签"); Cursor=Cursors.Hand;
        MouseEnter+=delegate { note.RevealEdge(); }; Click+=delegate { note.RevealEdge(); };
        menu.Items.Add(Loc.T("取消贴边吸附"),null,delegate { note.DetachEdge(); }); MenuDesign.Apply(menu); ContextMenuStrip=menu;
    }
    internal void SetTabBounds(Rectangle bounds) {
        MaximumSize=Size.Empty; Bounds=bounds; MaximumSize=bounds.Size;
        using(var path=NoteIconButton.Rounded(new RectangleF(0,0,Width,Height),2)) {
            Region previous=Region; Region=new Region(path); if(previous!=null) previous.Dispose();
        }
    }
    protected override void Dispose(bool disposing) { if(disposing) menu.Dispose(); base.Dispose(disposing); }
}

class BubbleWindow : DpiWindow {
    readonly NoteWindow note;
    Point start, origin;
    bool moved;
    readonly ContextMenuStrip menu;
    internal BubbleWindow(NoteWindow owner) {
        note = owner; FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual; AutoScaleMode=AutoScaleMode.None; MinimumSize=new Size(1,1); MaximumSize=new Size(UiMetrics.Px(this,40),UiMetrics.Px(this,40)); Size = MaximumSize;
        BackColor = Color.FromArgb(28,59,54); DoubleBuffered = true;
        using(var path=NoteIconButton.Rounded(new RectangleF(0,0,Width,Height),Width*.24F)) Region=new Region(path);
        Location = note.Data.BallX == int.MinValue ? new Point(note.Right-48,note.Top) : new Point(note.Data.BallX,note.Data.BallY);
        AccessibleName = Loc.T("展开 Sticky 便签"); Cursor = Cursors.Hand;
        menu = new ContextMenuStrip();
        menu.Items.Add(Loc.T("关闭（保留内容）"), null, delegate { note.app.Save(); note.HideNote(); });
        menu.Items.Add(Loc.T("删除便签…"), null, delegate { note.app.Delete(note); });
        MenuDesign.Apply(menu); ContextMenuStrip = menu;
        MouseDown += delegate(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left) return;
            start = Cursor.Position; origin = Location; moved = false; Capture = true;
        };
        MouseMove += delegate(object sender, MouseEventArgs e) {
            if (!Capture || e.Button != MouseButtons.Left) return;
            Point point = Cursor.Position; int dx=point.X-start.X, dy=point.Y-start.Y;
            if (Math.Abs(dx)+Math.Abs(dy)>4) moved = true;
            if (moved && !note.Data.Locked) Location = new Point(origin.X+dx,origin.Y+dy);
        };
        MouseUp += delegate(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left) return;
            Capture = false;
            if (!moved) note.Expand(); else { EnsureVisible(); note.app.Changed(); }
        };
    }
    internal void EnsureVisible() {
        Rectangle area = Screen.FromRectangle(Bounds).WorkingArea;
        Location = new Point(Math.Max(area.Left,Math.Min(Left,area.Right-Width)), Math.Max(area.Top,Math.Min(Top,area.Bottom-Height)));
        note.Data.BallX = Left; note.Data.BallY = Top;
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        StickyBrand.Draw(e.Graphics,ClientRectangle);
    }
    protected override void Dispose(bool disposing) { if (disposing) menu.Dispose(); base.Dispose(disposing); }
}


static class Halftone {
    internal static void Draw(Graphics graphics, Rectangle rect, Color ink, int pitch = 16) {
        System.Drawing.Drawing2D.SmoothingMode previous = graphics.SmoothingMode;
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (Brush backdrop = new SolidBrush(Color.FromArgb(14,17,28))) graphics.FillRectangle(backdrop,rect);
        using (Brush dots = new SolidBrush(Color.FromArgb(65,ink))) {
            for (int y=pitch/2;y<rect.Height;y+=pitch) for (int x=pitch/2;x<rect.Width;x+=pitch) {
                float radius=.65F;
                graphics.FillEllipse(dots,rect.Left+x-radius,rect.Top+y-radius,radius*2,radius*2);
            }
        }
        graphics.SmoothingMode = previous;
    }
}


static class NoteMaterial {
    internal static Color BaseColor(Color pigment) { return Color.FromArgb((int)(pigment.R*.2+255*.8),(int)(pigment.G*.2+255*.8),(int)(pigment.B*.2+255*.8)); }
    internal static Color SurfaceColor(string style,Color pigment) {
        Color paper=style=="engraving" ? Color.FromArgb(244,240,230) : style=="rain" ? Color.FromArgb(226,240,239) : Color.FromArgb(236,237,250);
        float amount=style=="engraving" ? .04F : style=="rain" ? .12F : .09F;
        return Color.FromArgb((int)(paper.R*(1-amount)+pigment.R*amount),(int)(paper.G*(1-amount)+pigment.G*amount),(int)(paper.B*(1-amount)+pigment.B*amount));
    }
    internal static void Draw(Graphics graphics,Rectangle rect,string style,Color? tint=null) {
        if(rect.Width<=0 || rect.Height<=0) return;
        Color pigment=tint ?? Color.Coral;
        using(Brush fill=new SolidBrush(SurfaceColor(style,pigment))) graphics.FillRectangle(fill,rect);
        if(style=="engraving") {
            using(var line=new Pen(Color.FromArgb(24,91,78,59))) {
                for(int y=rect.Top+5;y<rect.Bottom;y+=7) {
                    graphics.DrawLine(line,rect.Left+3,y,rect.Left+11,y-4);
                    graphics.DrawLine(line,rect.Right-11,y,rect.Right-3,y-4);
                }
            }
        }
        if(style=="rain") {
            using(var wash=new SolidBrush(Color.FromArgb(32,pigment))) {
                graphics.FillEllipse(wash,rect.Left-30,rect.Top,45,rect.Height);
                graphics.FillEllipse(wash,rect.Right-10,rect.Top+30,30,rect.Height);
            }
            using(var wash=new SolidBrush(Color.FromArgb(28,81,168,156))) graphics.FillEllipse(wash,rect.Left,rect.Bottom-10,rect.Width,25);
        }
        if(style=="frost") {
            Rectangle band=new Rectangle(rect.Left,rect.Bottom-Math.Min(10,rect.Height),rect.Width,Math.Min(10,rect.Height));
            using(var fade=new System.Drawing.Drawing2D.LinearGradientBrush(band,Color.FromArgb(0,pigment),Color.FromArgb(90,pigment),90F)) graphics.FillRectangle(fade,band);
        }
        if(style=="bubble") {
            using(Pen shine=new Pen(Color.FromArgb(210,Color.White),1F)) graphics.DrawLine(shine,rect.Left+8,rect.Top+1,rect.Right-8,rect.Top+1);
            using(Pen shade=new Pen(Color.FromArgb(35,pigment),1F)) graphics.DrawLine(shade,rect.Left+8,rect.Bottom-2,rect.Right-8,rect.Bottom-2);
        }
    }
}

static class StickyBrand {
    // Same 100-unit geometry and colors as macOS StickyLogo and Assets/StickyLogo.svg.
    // Draw vectors directly at device resolution; no dependency on external PNG files.
    internal static void Draw(Graphics g,Rectangle rect) {
        var state=g.Save(); g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TranslateTransform(rect.Left,rect.Bottom); g.ScaleTransform(rect.Width/100F,-rect.Height/100F);
        using(var ink=new SolidBrush(Color.FromArgb(28,59,54)))
        using(var paper=new SolidBrush(Color.FromArgb(247,240,214)))
        using(var fold=new SolidBrush(Color.FromArgb(194,166,102))) {
            using(var path=NoteIconButton.Rounded(new RectangleF(0,0,100,100),24)) g.FillPath(ink,path);
            using(var path=new System.Drawing.Drawing2D.GraphicsPath()) {
                path.AddLine(32,79,68,79); path.AddBezier(68,79,73,79,76,76,76,71);
                path.AddLine(76,71,76,38); path.AddLine(76,38,59,21); path.AddLine(59,21,32,21);
                path.AddBezier(32,21,27,21,24,24,24,29); path.AddLine(24,29,24,71);
                path.AddBezier(24,71,24,76,27,79,32,79); path.CloseFigure(); g.FillPath(paper,path);
            }
            using(var path=new System.Drawing.Drawing2D.GraphicsPath()) {
                path.AddLine(59,21,59,32); path.AddBezier(59,32,59,36,61,38,65,38);
                path.AddLine(65,38,76,38); path.CloseFigure(); g.FillPath(fold,path);
            }
            g.TranslateTransform(50,55); g.RotateTransform(-22.918F); g.TranslateTransform(-50,-55);
            using(var path=NoteIconButton.Rounded(new RectangleF(42,64,16,6),3)) g.FillPath(ink,path);
            g.FillRectangle(ink,46,53,8,13);
            g.FillPolygon(ink,new PointF[]{new PointF(46,57),new PointF(40,51),new PointF(60,51),new PointF(54,57)});
            using(var pen=new Pen(ink,3)) { pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round; g.DrawLine(pen,50,51,50,40); }
        }
        g.Restore(state);
    }
}

sealed class WakeHotKey : NativeWindow, IDisposable {
    readonly Action wake;
    bool registered;
    [DllImport("user32.dll",SetLastError=true)] static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
    internal WakeHotKey(Action callback) {
        wake=callback; CreateHandle(new CreateParams());
        registered=RegisterHotKey(Handle,1,0x4000|0x0002|0x0004,0x53);
        if(!registered) MessageBox.Show(Loc.T("快捷键可能被占用，请使用菜单栏显示全部。"),"Sticky");
    }
    protected override void WndProc(ref Message m) { if(m.Msg==0x312 && m.WParam.ToInt32()==1) wake(); base.WndProc(ref m); }
    public void Dispose() { if(registered) UnregisterHotKey(Handle,1); DestroyHandle(); }
}

// Session-scoped identities avoid accidentally binding a different window after a restart.
sealed class WindowFollower : IDisposable {
    readonly NoteWindow note;
    readonly bool appMode;
    readonly System.Windows.Forms.Timer timer;
    readonly DateTime deadline=DateTime.UtcNow.AddSeconds(10);
    IntPtr target;
    uint pid;
    System.Diagnostics.Process process;
    Point offset;
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left,Top,Right,Bottom; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window,out RECT rect);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr window);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr window,out uint processId);
    delegate bool EnumWindowProc(IntPtr window,IntPtr data);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumWindowProc callback,IntPtr data);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowTextLength(IntPtr window);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr window,int attribute,out int value,int size);
    static uint Pid(IntPtr window) { uint p; GetWindowThreadProcessId(window,out p); return p; }
    static bool Bounds(IntPtr window,out Rectangle bounds) {
        RECT r; bounds=Rectangle.Empty;
        if(!GetWindowRect(window,out r) || r.Right<=r.Left || r.Bottom<=r.Top) return false;
        bounds=Rectangle.FromLTRB(r.Left,r.Top,r.Right,r.Bottom); return true;
    }
    internal static bool SnapRectangle(Rectangle note,Rectangle target,out Rectangle snapped) {
        snapped=note; int best=19; Point position=note.Location;
        if(note.Bottom>target.Top+12 && note.Top<target.Bottom-12) {
            int left=Math.Abs(note.Right-target.Left),right=Math.Abs(note.Left-target.Right);
            if(left<best) { best=left; position=new Point(target.Left-note.Width,note.Top); }
            if(right<best) { best=right; position=new Point(target.Right,note.Top); }
        }
        if(note.Right>target.Left+12 && note.Left<target.Right-12) {
            int top=Math.Abs(note.Bottom-target.Top),bottom=Math.Abs(note.Top-target.Bottom);
            if(top<best) { best=top; position=new Point(note.Left,target.Top-note.Height); }
            if(bottom<best) { best=bottom; position=new Point(note.Left,target.Bottom); }
        }
        if(best>18) return false; snapped.Location=position; return true;
    }
    internal static bool FindSnap(Rectangle note,out IntPtr target,out Rectangle snapped) {
        IntPtr found=IntPtr.Zero; Rectangle result=note;
        uint own=(uint)System.Diagnostics.Process.GetCurrentProcess().Id;
        EnumWindows(delegate(IntPtr window,IntPtr data) {
            if(Pid(window)==own || !IsWindowVisible(window) || IsIconic(window) || GetWindowTextLength(window)==0) return true;
            int cloaked=0; try { DwmGetWindowAttribute(window,14,out cloaked,4); } catch { }
            if(cloaked!=0) return true;
            Rectangle bounds,candidate;
            if(!Bounds(window,out bounds) || bounds.Width<100 || bounds.Height<80 || !SnapRectangle(note,bounds,out candidate)) return true;
            if(!Screen.FromRectangle(candidate).WorkingArea.Contains(candidate)) return true;
            found=window; result=candidate; return false;
        },IntPtr.Zero);
        target=found; snapped=result; return found!=IntPtr.Zero;
    }
    internal WindowFollower(NoteWindow note,bool appMode) {
        this.note=note; this.appMode=appMode;
        timer=new System.Windows.Forms.Timer { Interval=120 }; timer.Tick+=delegate { Tick(); }; timer.Start();
    }
    internal void UpdateOffset() { Rectangle r; if(Bounds(target,out r)) offset=new Point(note.Right-r.Right,note.Top-r.Top); }
    internal bool Attach(IntPtr window) {
        Rectangle rect; uint processId=Pid(window);
        if(window==IntPtr.Zero || !IsWindow(window) || !Bounds(window,out rect)) return false;
        try {
            var candidate=System.Diagnostics.Process.GetProcessById((int)processId);
            if(candidate.ProcessName=="explorer" && String.IsNullOrEmpty(candidate.MainWindowTitle)) { candidate.Dispose(); return false; }
            if(process!=null) process.Dispose(); process=candidate;
        } catch { return false; }
        target=window; pid=processId; offset=new Point(-12,12);
        note.FollowStatus(Loc.T("跟随：")+process.ProcessName);
        return true;
    }
    internal void PollForTest() { Tick(); }
    void HideForTarget() { note.Hide(); note.FollowingHidden=true; }
    void Tick() {
        if(note.IsDisposed || note.FollowSuspended) return;
        IntPtr front=GetForegroundWindow(); uint frontPid=Pid(front);
        uint own=(uint)System.Diagnostics.Process.GetCurrentProcess().Id;
        Rectangle rect;
        if(process==null) {
            if(DateTime.UtcNow>deadline) { note.UnbindWindow(); note.FollowStatus(Loc.T("未选择目标，请重试")); return; }
            if(front==IntPtr.Zero || frontPid==own || !IsWindowVisible(front) || IsIconic(front) || !Bounds(front,out rect)) return;
            if(!Attach(front)) return;
        }
        try { if(process.HasExited) { note.UnbindWindow(); return; } } catch { note.UnbindWindow(); return; }
        if(appMode && frontPid==pid && IsWindowVisible(front)) target=front;
        if(!IsWindow(target) || Pid(target)!=pid) {
            if(!appMode) note.UnbindWindow(); else HideForTarget(); return;
        }
        int cloaked=0; try { DwmGetWindowAttribute(target,14,out cloaked,4); } catch { }
        if((frontPid!=pid && frontPid!=own) || (!appMode && frontPid==pid && front!=target) || !IsWindowVisible(target) || IsIconic(target) || cloaked!=0 || !Bounds(target,out rect)) { HideForTarget(); return; }
        note.FollowMove(rect,offset);
    }
    public void Dispose() { timer.Stop(); timer.Dispose(); if(process!=null) process.Dispose(); }
}
