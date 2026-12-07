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
[assembly: System.Reflection.AssemblyFileVersion("0.5.0.0")]

static class Loc {
    static readonly string path=Path.Combine(Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DesktopNotes"),"language.txt");
    static string language=Read();
    static string Read() { try { return File.ReadAllText(path).Trim(); } catch { return "zh-Hans"; } }
    static readonly Dictionary<string,string> english=new Dictionary<string,string> {
        {"绑定窗口…", "Attach to a window…"},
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
    public int FrostColorArgb = 0;
    public int DotColorArgb = 0;
    public float FontSize = 12;
    public string Style = "classic";
    public string EdgeDock = null;
    public bool Collapsed = false;
    public int BallX = int.MinValue, BallY = int.MinValue;
}
public class NoteStore { public List<NoteData> Notes = new List<NoteData>(); }

static class Program {
    [STAThread] static void Main() {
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
    internal NotesApp() {
        Directory.CreateDirectory(folder);
        tray = new NotifyIcon();
        using (Bitmap bitmap = new Bitmap(32,32)) {
            using (Graphics g = Graphics.FromImage(bitmap)) {
                g.Clear(Color.Transparent);
                g.FillRectangle(Brushes.Goldenrod, 3,3,26,26);
                g.FillRectangle(Brushes.LemonChiffon, 5,5,22,22);
                g.DrawLine(Pens.DarkGoldenrod, 9,12,23,12);
                g.DrawLine(Pens.DarkGoldenrod, 9,17,23,17);
                g.DrawLine(Pens.DarkGoldenrod, 9,22,18,22);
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
        tray.ContextMenuStrip = menu;
        hotKey=new WakeHotKey(ShowAll);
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
            data = new NoteData { X = area.Left + 80 + (Windows.Count % 8)*24, Y = area.Top + 80 + (Windows.Count % 8)*24 };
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
        if (!String.IsNullOrWhiteSpace(window.Data.Text) && MessageBox.Show(Loc.T("确定删除这张便签？"), Loc.T("删除便签"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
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
        hotKey.Dispose(); timer.Dispose(); tray.Visible = false; tray.Icon.Dispose(); tray.Dispose();
        foreach (NoteWindow window in Windows) window.Dispose();
        ExitThread();
    }
}

class NoteWindow : Form {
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
        if(IsMaterial) return NoteMaterial.BaseColor(FrostInk);
        return NotesApp.Colors[Math.Max(0,Math.Min(3,Data.ColorIndex))];
    } }
    internal Color DotInk { get { return Data.DotColorArgb == 0 ? NotesApp.DotColors[0] : Color.FromArgb(Data.DotColorArgb); } }
    internal Color FrostInk { get { return Data.FrostColorArgb == 0 ? NotesApp.FrostColors[Data.Style=="engraving"?5:Data.Style=="rain"?1:Data.Style=="bubble"?4:0] : Color.FromArgb(Data.FrostColorArgb); } }
    readonly RichTextBox editor;
    bool formatting;
    readonly Dictionary<string,Font> textFonts=new Dictionary<string,Font>();
    Font TextFont(string family,float size,FontStyle style=FontStyle.Regular) {
        string key=family+"/"+size.ToString(System.Globalization.CultureInfo.InvariantCulture)+"/"+(int)style;
        Font font; if(!textFonts.TryGetValue(key,out font)) { font=new Font(family,size,style); textFonts.Add(key,font); }
        return font;
    }
    readonly Panel header, footer, body;
    readonly Label title, status, grip;
    readonly ContextMenuStrip menu;
    readonly ToolTip tips = new ToolTip();
    bool ready;
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
    internal NoteWindow(NotesApp owner, NoteData data) {
        app = owner; Data = data; if(Data.Style=="frost") { Data.Style="classic"; Data.ColorIndex=0; } if (Data.Style == "minimal") { Data.Style="classic"; Data.ColorIndex=1; } if (Data.Style == "feather") Data.Style = "engraving";
        try { Icon=new Icon(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","Sticky.ico")); } catch { }
        if(Data.EdgeDock!="top" && Data.EdgeDock!="left" && Data.EdgeDock!="right") Data.EdgeDock=null;
        Text = "Sticky"; FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual; MinimumSize = new Size(320,180);
        Bounds = new Rectangle(data.X, data.Y, Math.Max(320,data.Width), Math.Max(180,data.Height));
        ShowInTaskbar = false; Font = new Font("Microsoft YaHei UI", 10F);
        Padding = new Padding(0); KeyPreview = true;
        header = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10,0,4,0) };
        title = new Label { Text = "Sticky", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        Button add = Button("＋", 34); add.Click += delegate { app.Create(null); };
        pinButton = Button("📌", 34); pinButton.Click += delegate { Data.Pinned = !Data.Pinned; RefreshStyle(); app.Changed(); };
        Button ball = Button("◈", 30); ball.Click += delegate { Collapse(); };
        tips.SetToolTip(ball, Loc.T("缩成悬浮球"));
        Button more = Button("···", 34);
        Button close = Button("×", 30); close.Click += delegate { app.Save(); HideNote(); };
        header.Controls.Add(title); header.Controls.Add(add); header.Controls.Add(ball); header.Controls.Add(pinButton); header.Controls.Add(more); header.Controls.Add(close);
        footer = new Panel { Dock = DockStyle.Bottom, Height = 27, Padding = new Padding(12,0,5,0) };
        status = new Label { Dock = DockStyle.Fill, Text = Loc.T("自动保存"), ForeColor = Color.FromArgb(115,108,83), Font = new Font("Microsoft YaHei UI", 8F), TextAlign = ContentAlignment.MiddleLeft };
        grip = new Label { Dock = DockStyle.Right, Width = 20, Text = "◢", TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(150,140,112), Cursor = Cursors.SizeNWSE };
        footer.Controls.Add(status); footer.Controls.Add(grip);
        body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14,7,12,8) };
        editor = new RichTextBox { Multiline = true, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill, AcceptsTab = true, DetectUrls = false, ScrollBars = RichTextBoxScrollBars.Vertical, Font = TextFont("Microsoft YaHei UI", 12F), ForeColor = Color.FromArgb(53,51,43), Text = data.Text ?? "", MaxLength = 0 };
        body.Controls.Add(editor); Controls.Add(body); Controls.Add(footer); Controls.Add(header);
        menu = new ContextMenuStrip();
        menu.Items.Add(Loc.T("新建便签    Ctrl+N"), null, delegate { app.Create(null); });
        ToolStripMenuItem pinned = new ToolStripMenuItem(Loc.T("始终置顶"));
        pinned.Click += delegate { Data.Pinned = !Data.Pinned; RefreshStyle(); app.Changed(); };
        menu.Items.Add(pinned);
        ToolStripMenuItem dockTop=new ToolStripMenuItem(Loc.T("吸附到顶部"));
        ToolStripMenuItem dockLeft=new ToolStripMenuItem(Loc.T("吸附到左侧"));
        ToolStripMenuItem dockRight=new ToolStripMenuItem(Loc.T("吸附到右侧"));
        dockTop.Click+=delegate { DockTo("top"); }; dockLeft.Click+=delegate { DockTo("left"); }; dockRight.Click+=delegate { DockTo("right"); };
        menu.Items.Add(dockTop); menu.Items.Add(dockLeft); menu.Items.Add(dockRight);
        menu.Items.Add(Loc.T("取消贴边吸附"),null,delegate { DetachEdge(); });
        menu.Items.Add(Loc.T("绑定窗口…"),null,delegate { BeginFollow(false); });
        menu.Items.Add(Loc.T("跟随 App…"),null,delegate { BeginFollow(true); });
        menu.Items.Add(Loc.T("取消窗口跟随"),null,delegate { UnbindWindow(); });
        ToolStripMenuItem locked = new ToolStripMenuItem(Loc.T("锁定位置与大小"));
        locked.Click += delegate { Data.Locked = !Data.Locked; RefreshStyle(); app.Changed(); };
        menu.Items.Add(locked);
        ToolStripMenuItem colors = new ToolStripMenuItem(Loc.T("便签颜色"));
        string[] names = { Loc.T("暖黄"), Loc.T("护眼绿"), Loc.T("浅蓝"), Loc.T("淡粉"), Loc.T("暖白"), Loc.T("冷灰") };
        string[] frostNames = { Loc.T("暖橙"), Loc.T("湖蓝"), Loc.T("薄荷"), Loc.T("玫粉"), Loc.T("淡紫"), Loc.T("烟灰") };
        string[] dotNames = { Loc.T("雾蓝"), Loc.T("薄荷"), Loc.T("蜜桃"), Loc.T("玫粉"), Loc.T("暖白"), Loc.T("冷灰") };
        for (int i=0; i<names.Length; i++) {
            int index=i;
            colors.DropDownItems.Add(names[i], null, delegate {
                if (Data.Style == "pixel") Data.DotColorArgb=NotesApp.DotColors[index].ToArgb();
                else if (IsMaterial) Data.FrostColorArgb=NotesApp.FrostColors[index].ToArgb();
                else { Data.Style="classic"; Data.ColorIndex=Math.Min(3,index); }
                RefreshStyle(); app.Changed();
            });
        }
        ToolStripMenuItem customDot = new ToolStripMenuItem(Loc.T("自定义点阵颜色…"));
        customDot.Click += delegate {
            using (ColorDialog dialog = new ColorDialog { Color=IsMaterial?FrostInk:DotInk, FullOpen=true }) {
                if (dialog.ShowDialog(this)==DialogResult.OK) { if (IsMaterial) Data.FrostColorArgb=dialog.Color.ToArgb(); else Data.DotColorArgb=dialog.Color.ToArgb(); RefreshStyle(); app.Changed(); }
            }
        };
        colors.DropDownItems.Add(customDot);
        menu.Items.Add(colors);
        ToolStripMenuItem styles = new ToolStripMenuItem(Loc.T("便签样式"));
        string[] styleNames = { Loc.T("经典纸条"), Loc.T("点阵"), Loc.T("铅笔素描"), Loc.T("水彩"), Loc.T("泡泡玻璃") };
        string[] styleKeys = { "classic", "pixel", "engraving", "rain", "bubble" };
        for (int i=0; i<styleKeys.Length; i++) {
            string key = styleKeys[i];
            ToolStripMenuItem choice = new ToolStripMenuItem(styleNames[i]);
            choice.Click += delegate { Data.Style = key; RefreshStyle(); app.Changed(); };
            styles.DropDownItems.Add(choice);
        }
        menu.Items.Add(styles);
        menu.Items.Add(Loc.T("缩成悬浮球"), null, delegate { Collapse(); });
        menu.Items.Add(Loc.T("快捷键与 Markdown"), null, delegate {
            MessageBox.Show(Loc.T("Ctrl + / -：放大 / 缩小字号\nCtrl+0：恢复字号\nCtrl+1…6：标题级别，再按取消\nCtrl+B / Ctrl+I：粗体 / 斜体\n\n支持 # 至 ###### 标题、**粗体**、*斜体* 和 `代码`，保留 Markdown 标记。"), "Sticky");
        });
        menu.Items.Add(Loc.T("显示所有便签"), null, delegate { app.ShowAll(); });
        menu.Items.Add(Loc.T("收起这张（保留内容）"), null, delegate { app.Save(); HideNote(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Loc.T("删除这张便签…"), null, delegate { app.Delete(this); });
        menu.Items.Add(Loc.Menu(app.Save));
        menu.Opening += delegate {
            pinned.Checked = Data.Pinned; locked.Checked = Data.Locked;
            dockTop.Checked=Data.EdgeDock=="top"; dockLeft.Checked=Data.EdgeDock=="left"; dockRight.Checked=Data.EdgeDock=="right";
            dockTop.Enabled=dockLeft.Enabled=dockRight.Enabled=!Data.Locked;
            bool pixel=Data.Style=="pixel", frost=IsMaterial; colors.Text=pixel?Loc.T("点阵颜色"):frost?Loc.T("材质颜色"):Loc.T("便签颜色"); customDot.Visible=pixel || frost; customDot.Text=Loc.T("自定义颜色…"); colors.Visible=true;
            for (int i=0;i<names.Length;i++) { colors.DropDownItems[i].Text=pixel?dotNames[i]:frost?frostNames[i]:names[i]; colors.DropDownItems[i].Visible=pixel || frost || i<4; }
            for (int i=0; i<styleKeys.Length; i++) ((ToolStripMenuItem)styles.DropDownItems[i]).Checked = Data.Style == styleKeys[i];
        };
        header.Paint += delegate(object sender, PaintEventArgs e) {
            if (Data.Style == "pixel") Halftone.Draw(e.Graphics, header.ClientRectangle, DotInk);
            else if (IsMaterial) NoteMaterial.Draw(e.Graphics,header.ClientRectangle,Data.Style,FrostInk);
        };
        body.Paint += delegate(object sender, PaintEventArgs e) {
            if (Data.Style == "pixel") Halftone.Draw(e.Graphics, body.ClientRectangle, DotInk);
            else if (IsMaterial) NoteMaterial.Draw(e.Graphics,body.ClientRectangle,Data.Style,FrostInk);
        };
        footer.Paint += delegate(object sender, PaintEventArgs e) {
            if (Data.Style == "pixel") Halftone.Draw(e.Graphics, footer.ClientRectangle, DotInk);
            else if (IsMaterial) NoteMaterial.Draw(e.Graphics,footer.ClientRectangle,Data.Style,FrostInk);
        };
        ContextMenuStrip editMenu = new ContextMenuStrip();
        editMenu.Items.Add(Loc.T("撤销"), null, delegate { editor.Undo(); });
        editMenu.Items.Add(Loc.T("剪切"), null, delegate { editor.Cut(); });
        editMenu.Items.Add(Loc.T("复制"), null, delegate { editor.Copy(); });
        editMenu.Items.Add(Loc.T("粘贴"), null, delegate { editor.SelectedText = Clipboard.ContainsText() ? Clipboard.GetText() : ""; });
        editMenu.Items.Add(Loc.T("全选"), null, delegate { editor.SelectAll(); });
        ToolStripMenuItem operations = new ToolStripMenuItem(Loc.T("便签操作"));
        operations.Click += delegate { menu.Show(Cursor.Position); };
        editMenu.Items.Add(new ToolStripSeparator()); editMenu.Items.Add(operations);
        editor.ContextMenuStrip = editMenu;
        title.ContextMenuStrip = header.ContextMenuStrip = menu;
        more.Click += delegate { menu.Show(more, new Point(0, more.Height)); };
        title.MouseDown += Drag; header.MouseDown += Drag;
        title.MouseMove += DragMove; header.MouseMove += DragMove;
        title.MouseUp += DragEnd; header.MouseUp += DragEnd;
        grip.MouseDown += delegate(object sender, MouseEventArgs e) { if (!Data.Locked && e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)17, IntPtr.Zero); } };
        editor.TextChanged += delegate { if (formatting) return; edgeEditing=ready; Data.Text = editor.Text; RenderMarkdown(); app.Changed(); };
        LocationChanged += delegate { CaptureBounds(); }; SizeChanged += delegate { CaptureBounds(); };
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
        Button button = new Button { Text = text, Dock = DockStyle.Right, Width = width, FlatStyle = FlatStyle.Flat, TabStop = false, Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        button.Paint += delegate(object sender,PaintEventArgs e) {
            if(!IsMaterial) return;
            NoteMaterial.Draw(e.Graphics,button.ClientRectangle,Data.Style,FrostInk);
            TextRenderer.DrawText(e.Graphics,button.Text,button.Font,button.ClientRectangle,Color.FromArgb(40,58,53),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
        };
        return button;
    }
    Point dragStart, dragOrigin;
    void Drag(object sender, MouseEventArgs e) {
        if (Data.Locked || e.Button != MouseButtons.Left) return;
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
    void RefreshStyle() {
        Color color = NoteColor;
        Color ink = Data.Style == "pixel" ? Color.FromArgb(186,191,255) : Data.Style == "frost" ? Color.FromArgb(26,59,46) : Color.FromArgb(53,51,43);
        BackColor = color; editor.BackColor = color;
        header.BackColor = ControlPaint.Dark(color, 0.03F); footer.BackColor = color;
        ForeColor = editor.ForeColor = title.ForeColor = status.ForeColor = grip.ForeColor = ink;
        foreach (Control control in header.Controls) control.ForeColor = ink;
        editor.Font = TextFont(Data.Style == "pixel" ? "Consolas" : "Microsoft YaHei UI", Math.Max(8,Math.Min(28,Data.FontSize)));
        Padding = new Padding(0);
        if (bubble != null) { bubble.TopMost = Data.Pinned; bubble.Invalidate(); }
        body.Padding = Data.Style == "pixel" ? new Padding(16,12,16,Math.Min(64,Math.Max(16,ClientSize.Height/6))) : new Padding(14,7,12,8);
        body.Invalidate(); footer.Invalidate(); header.Invalidate();
        pinButton.Text = Data.Pinned ? "📌" : Loc.T("置顶"); pinButton.AccessibleName = Data.Pinned ? Loc.T("取消置顶") : Loc.T("始终置顶"); tips.SetToolTip(pinButton, Data.Pinned ? Loc.T("已置顶 · 点击取消") : Loc.T("未置顶 · 点击置顶"));
        TopMost = Data.Pinned; RenderMarkdown();
        title.Text = Data.Locked ? Loc.T("Sticky · 锁定") : "Sticky";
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
        bubble.TopMost = Data.Pinned; bubble.EnsureVisible(); bubble.Show(); Hide(); app.Changed();
    }
    internal void Expand() { FollowSuspended=false; if (bubble != null) bubble.Hide(); Data.Collapsed = false; edgeHidden=false; if(edgeTab!=null) edgeTab.Hide(); EnsureVisible(); Show(); Activate(); if(Data.EdgeDock!=null) StartEdgeDock(); app.Changed(); }
    internal void HideNote() { FollowSuspended=true; StopEdgeDock(); if (bubble != null) bubble.Hide(); Hide(); }
    protected override void WndProc(ref Message m) {
        if (Data != null && Data.Locked && m.Msg == 0x112) {
            long command = m.WParam.ToInt64() & 0xFFF0;
            if (command == 0xF010 || command == 0xF000) return;
        }
        if(m.Msg==0x231) { edgeMoving=true; edgeEditing=false; }
        base.WndProc(ref m);
        if(m.Msg==0x232) { edgeMoving=false; FinishEdgeDrag(); }
    }
    internal static string NearestEdge(Rectangle r,Rectangle area) {
        int top=Math.Abs(area.Top-r.Top),left=Math.Abs(area.Left-r.Left),right=Math.Abs(area.Right-r.Right);
        int nearest=Math.Min(top,Math.Min(left,right)); if(nearest>18) return null;
        return nearest==top?"top":nearest==left?"left":"right";
    }
    void FinishEdgeDrag() {
        if(!ready || Data.Locked) return;
        if(follower!=null) { follower.UpdateOffset(); return; }
        Data.EdgeDock=NearestEdge(Bounds,Screen.FromRectangle(Bounds).WorkingArea);
        if(Data.EdgeDock!=null) StartEdgeDock(); else { StopEdgeDock(); TopMost=Data.Pinned; }
        CaptureBounds(); app.Changed();
    }
    void PositionEdge() {
        if(edgeApplying || Data.EdgeDock==null) return;
        edgeApplying=true;
        try {
            Rectangle area=Screen.FromRectangle(Bounds).WorkingArea; lastEdgeArea=area;
            Size=new Size(Math.Min(Width,area.Width),Math.Min(Height,area.Height));
            int x=Math.Max(area.Left,Math.Min(Left,area.Right-Width)),y=Math.Max(area.Top,Math.Min(Top,area.Bottom-Height));
            if(Data.EdgeDock=="top") y=area.Top; else if(Data.EdgeDock=="left") x=area.Left; else x=area.Right-Width;
            Location=new Point(x,y);
            if(edgeTab==null) edgeTab=new EdgeTabWindow(this);
            edgeTab.Bounds=Data.EdgeDock=="top"?new Rectangle(Left+Width/2-24,area.Top,48,9):new Rectangle(Data.EdgeDock=="left"?area.Left:area.Right-9,Top+Height/2-24,9,48);
        } finally { edgeApplying=false; }
    }
    Point? motionOrigin;
    void CancelFade() { if(motionTimer!=null) { motionTimer.Stop(); motionTimer.Dispose(); motionTimer=null; } if(motionOrigin.HasValue) { Location=motionOrigin.Value; motionOrigin=null; } Opacity=1; }
    void Fade(bool show,Action finished,bool docking=false) {
        CancelFade();
        if(!SystemInformation.IsMenuAnimationEnabled) { if(show) Show(); if(finished!=null) finished(); return; }
        Point origin=Location; motionOrigin=origin;
        int distance=docking ? -18 : (Data.EdgeDock=="top" ? Height:Width)+12;
        int dx=Data.EdgeDock=="left" ? -distance : Data.EdgeDock=="right" ? distance : 0;
        int dy=Data.EdgeDock=="top" ? -distance : 0;
        if(show) { Location=new Point(origin.X+dx,origin.Y+dy); Opacity=1; Show(); }
        var clock=System.Diagnostics.Stopwatch.StartNew();
        motionTimer=new System.Windows.Forms.Timer { Interval=16 };
        motionTimer.Tick+=delegate {
            double t=Math.Min(1,clock.Elapsed.TotalMilliseconds/(show ? (docking ? 460:300):360));
            double progress=show ? (docking ? (t>=1 ? 0:Math.Max(-12.0/Math.Max(1,Math.Abs(distance)),Math.Exp(-7*t)*Math.Cos(10*t))) : Math.Pow(1-t,3)) : t*t*(3-2*t);
            Location=new Point(origin.X+(int)(dx*progress),origin.Y+(int)(dy*progress));
            Opacity=1;
            if(t>=1) { motionTimer.Stop(); motionTimer.Dispose(); motionTimer=null; if(finished!=null) finished(); Location=origin; motionOrigin=null; Opacity=1; }
        }; motionTimer.Start();
    }
    void BeginFollow(bool appMode) {
        if(Data.Locked) return;
        UnbindWindow(); DetachEdge(); FollowSuspended=false;
        follower=new WindowFollower(this,appMode);
        status.Text=Loc.T("请在 10 秒内切换到目标窗口"); Activate();
    }
    internal void UnbindWindow() {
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
        if(Data.Locked || (edge!="top" && edge!="left" && edge!="right")) return;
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
        if(Bounds.Contains(point) || Control.MouseButtons!=MouseButtons.None || (edgeEditing && ContainsFocus) || menu.Visible || (editor.ContextMenuStrip!=null && editor.ContextMenuStrip.Visible) || (ActiveForm!=null && ActiveForm!=this)) { edgeOutsideSince=null; return; }
        if(!edgeOutsideSince.HasValue) edgeOutsideSince=DateTime.UtcNow;
        if((DateTime.UtcNow-edgeOutsideSince.Value).TotalMilliseconds>=650) { PositionEdge(); edgeHidden=true; Fade(false,delegate { Hide(); edgeTab.Show(); }); edgeOutsideSince=null; }
    }
    internal void RevealEdge() {
        if(Data.EdgeDock==null) return;
        edgeHidden=false; if(edgeTab!=null) edgeTab.Hide(); edgeEditing=false; edgeOutsideSince=null;
        edgeHoverReveal=true; TopMost=true; Fade(true,null); edgeHoverReveal=false; BringToFront();
    }
    internal void DetachEdge() { bool hidden=edgeHidden; Data.EdgeDock=null; StopEdgeDock(); TopMost=Data.Pinned; if(hidden) { Show(); Activate(); } app.Changed(); }
    protected override void Dispose(bool disposing) { if (disposing) { if(follower!=null) follower.Dispose(); if(motionTimer!=null) motionTimer.Dispose(); if(edgeTimer!=null) edgeTimer.Dispose(); if(edgeTab!=null) edgeTab.Dispose(); if (menu != null) menu.Dispose(); if (editor != null && editor.ContextMenuStrip != null) editor.ContextMenuStrip.Dispose(); tips.Dispose(); if (bubble != null) bubble.Dispose(); } base.Dispose(disposing); if(disposing) { foreach(Font font in textFonts.Values) font.Dispose(); textFonts.Clear(); } }
}


class EdgeTabWindow:Form {
    protected override bool ShowWithoutActivation { get { return true; } }
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    internal EdgeTabWindow(NoteWindow note) {
        FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; TopMost=true; StartPosition=FormStartPosition.Manual;
        BackColor=Color.FromArgb(28,59,54); AccessibleName=Loc.T("展开贴边便签"); Cursor=Cursors.Hand;
        MouseEnter+=delegate { note.RevealEdge(); }; Click+=delegate { note.RevealEdge(); };
        menu.Items.Add(Loc.T("取消贴边吸附"),null,delegate { note.DetachEdge(); }); ContextMenuStrip=menu;
    }
    protected override void Dispose(bool disposing) { if(disposing) menu.Dispose(); base.Dispose(disposing); }
}

class BubbleWindow : Form {
    readonly NoteWindow note;
    Point start, origin;
    bool moved;
    readonly ContextMenuStrip menu;
    internal BubbleWindow(NoteWindow owner) {
        note = owner; FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual; Size = new Size(48,48);
        BackColor = Color.Magenta; TransparencyKey = Color.Magenta; DoubleBuffered = true;
        Location = note.Data.BallX == int.MinValue ? new Point(note.Right-48,note.Top) : new Point(note.Data.BallX,note.Data.BallY);
        AccessibleName = Loc.T("展开 Sticky 便签"); Cursor = Cursors.Hand;
        menu = new ContextMenuStrip();
        menu.Items.Add(Loc.T("展开便签"), null, delegate { note.Expand(); });
        menu.Items.Add(Loc.T("关闭（保留内容）"), null, delegate { note.app.Save(); note.HideNote(); });
        menu.Items.Add(Loc.T("删除便签…"), null, delegate { note.app.Delete(note); });
        ContextMenuStrip = menu;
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
        if(StickyBrand.Logo!=null) e.Graphics.DrawImage(StickyBrand.Logo,new Rectangle(3,3,42,42));
    }
    protected override void Dispose(bool disposing) { if (disposing) menu.Dispose(); base.Dispose(disposing); }
}


static class Halftone {
    internal static void Draw(Graphics graphics, Rectangle rect, Color ink, int pitch = 8) {
        System.Drawing.Drawing2D.SmoothingMode previous = graphics.SmoothingMode;
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (Brush backdrop = new SolidBrush(Color.FromArgb(6,8,14))) graphics.FillRectangle(backdrop,rect);
        using (Brush dots = new SolidBrush(ink)) {
            for (int y=pitch/2;y<rect.Height;y+=pitch) for (int x=pitch/2;x<rect.Width;x+=pitch) {
                float radius=pitch*0.13F;
                graphics.FillEllipse(dots,rect.Left+x-radius,rect.Top+y-radius,radius*2,radius*2);
            }
        }
        graphics.SmoothingMode = previous;
    }
}


static class NoteMaterial {
    static readonly Image Atlas=LoadAtlas();
    static Image LoadAtlas() { try { return Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","material-brush-atlas.png")); } catch { return null; } }
    internal static Color BaseColor(Color pigment) { return Color.FromArgb((int)(pigment.R*.2+255*.8),(int)(pigment.G*.2+255*.8),(int)(pigment.B*.2+255*.8)); }
    internal static void Draw(Graphics graphics,Rectangle rect,string style,Color? tint=null) {
        if(rect.Width<=0 || rect.Height<=0) return;
        Color pigment=tint ?? Color.Coral;
        using(Brush fill=new SolidBrush(style=="frost"?Color.FromArgb(245,244,241):BaseColor(pigment))) graphics.FillRectangle(fill,rect);
        if((style=="engraving" || style=="rain") && Atlas!=null) {
            int half=Atlas.Width/2;
            graphics.DrawImage(Atlas,rect,new Rectangle(style=="engraving"?0:half,0,half,Atlas.Height),GraphicsUnit.Pixel);
            using(Brush tintWash=new SolidBrush(Color.FromArgb(style=="engraving"?12:38,pigment))) graphics.FillRectangle(tintWash,rect);
        }
        if(style=="frost") {
            Rectangle band=new Rectangle(rect.Left,rect.Bottom-Math.Min(10,rect.Height),rect.Width,Math.Min(10,rect.Height));
            using(var fade=new System.Drawing.Drawing2D.LinearGradientBrush(band,Color.FromArgb(0,pigment),Color.FromArgb(90,pigment),90F)) graphics.FillRectangle(fade,band);
        }
        if(style=="bubble") {
            using(Pen shine=new Pen(Color.FromArgb(210,Color.White),2.5F)) graphics.DrawLine(shine,rect.Left+12,rect.Top+3,rect.Right-12,rect.Top+3);
            using(Pen shade=new Pen(Color.FromArgb(25,Color.Black),2F)) graphics.DrawLine(shade,rect.Left+12,rect.Bottom-2,rect.Right-12,rect.Bottom-2);
        }
    }
}

static class StickyBrand {
    internal static readonly Image Logo=Load();
    static Image Load() { try { return Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","StickyIcon.png")); } catch { return null; } }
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
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr window,int attribute,out int value,int size);
    static uint Pid(IntPtr window) { uint p; GetWindowThreadProcessId(window,out p); return p; }
    static bool Bounds(IntPtr window,out Rectangle bounds) {
        RECT r; bounds=Rectangle.Empty;
        if(!GetWindowRect(window,out r) || r.Right<=r.Left || r.Bottom<=r.Top) return false;
        bounds=Rectangle.FromLTRB(r.Left,r.Top,r.Right,r.Bottom); return true;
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
