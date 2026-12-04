using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;

public class NoteData {
    public string Text = "";
    public int X = 100, Y = 100, Width = 320, Height = 300;
    public bool Pinned = true, Locked = false;
    public int ColorIndex = 0;
    public string Style = "classic";
    public bool Collapsed = false;
    public int BallX = int.MinValue, BallY = int.MinValue;
}
public class NoteStore { public List<NoteData> Notes = new List<NoteData>(); }

static class Program {
    [STAThread] static void Main() {
        bool first;
        using (Mutex mutex = new Mutex(true, "Local\\DesktopNotes.TextNotes.V1", out first)) {
            if (!first) { MessageBox.Show("便签已经运行，请在任务栏右下角的托盘里找到黄色便签图标。", "Sticky"); return; }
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
    readonly System.Windows.Forms.Timer timer;
    bool dirty, warned, exiting;
    internal static readonly Color[] Colors = { Color.FromArgb(255,243,190), Color.FromArgb(221,239,223), Color.FromArgb(222,234,251), Color.FromArgb(245,224,233) };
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
        tray.Text = "Sticky · 双击显示全部";
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("新建便签", null, delegate { Create(null); });
        menu.Items.Add("显示全部", null, delegate { ShowAll(); });
        menu.Items.Add("隐藏全部", null, delegate { HideAll(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出（保留内容）", null, delegate { Quit(); });
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += delegate { ShowAll(); };
        tray.Visible = true;
        timer = new System.Windows.Forms.Timer { Interval = 600 };
        timer.Tick += delegate { timer.Stop(); Save(); };
        NoteStore store = Load();
        foreach (NoteData data in store.Notes) Create(data);
        if (Windows.Count == 0) Create(null);
    }
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr icon);
    NoteStore Load() {
        if (!File.Exists(StorePath)) return new NoteStore();
        try { using (FileStream stream = File.OpenRead(StorePath)) return (NoteStore)new XmlSerializer(typeof(NoteStore)).Deserialize(stream); }
        catch {
            try { File.Copy(StorePath, StorePath + ".unreadable-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")); } catch { }
            MessageBox.Show("便签数据无法读取。将尝试恢复上一次保存的备份；原文件会尽可能保留。", "Sticky");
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
    internal void Changed() { dirty = true; timer.Stop(); timer.Start(); }
    internal bool Save() {
        if (!dirty) return true;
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
            if (!warned) { warned = true; MessageBox.Show("保存失败，内容仍在当前窗口中。请不要退出，检查磁盘空间及文件权限。\n\n" + error.Message, "Sticky"); }
            timer.Start(); return false;
        }
    }
    internal void Delete(NoteWindow window) {
        if (!String.IsNullOrWhiteSpace(window.Data.Text) && MessageBox.Show("确定删除这张便签？", "删除便签", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        int index = Windows.IndexOf(window);
        Windows.Remove(window); Changed();
        if (!Save()) { Windows.Insert(index, window); Changed(); return; }
        window.Dispose();
    }
    internal void ShowAll() { foreach (NoteWindow window in Windows) { window.EnsureVisible(); window.Expand(); } if (Windows.Count > 0) Windows[Windows.Count-1].Activate(); }
    void HideAll() { Save(); foreach (NoteWindow window in Windows) window.HideNote(); }
    void Quit() {
        if (exiting || !Save()) return;
        exiting = true;
        timer.Dispose(); tray.Visible = false; tray.Icon.Dispose(); tray.Dispose();
        foreach (NoteWindow window in Windows) window.Dispose();
        ExitThread();
    }
}

class NoteWindow : Form {
    internal readonly NoteData Data;
    internal readonly NotesApp app;
    BubbleWindow bubble;
    internal Color NoteColor { get { return Data.Style == "pixel" ? Color.FromArgb(14,17,28) : Data.Style == "minimal" ? Color.FromArgb(247,249,252) : NotesApp.Colors[Math.Max(0, Math.Min(3,Data.ColorIndex))]; } }
    readonly TextBox editor;
    readonly Panel header, footer;
    readonly Label title, status, grip;
    readonly Button pin;
    readonly ContextMenuStrip menu;
    readonly ToolTip tips = new ToolTip();
    bool ready;
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
    internal NoteWindow(NotesApp owner, NoteData data) {
        app = owner; Data = data;
        Text = "Sticky"; FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual; MinimumSize = new Size(320,180);
        Bounds = new Rectangle(data.X, data.Y, Math.Max(320,data.Width), Math.Max(180,data.Height));
        ShowInTaskbar = false; Font = new Font("Microsoft YaHei UI", 10F);
        Padding = new Padding(1); KeyPreview = true;
        header = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10,0,4,0) };
        title = new Label { Text = "Sticky", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        Button add = Button("＋", 34); add.Click += delegate { app.Create(null); };
        pin = Button("已置顶", 64); pin.Click += delegate { Data.Pinned = !Data.Pinned; RefreshStyle(); app.Changed(); };
        Button ball = Button("◈", 30); ball.Click += delegate { Collapse(); };
        tips.SetToolTip(ball, "缩成悬浮球");
        Button more = Button("···", 34);
        Button close = Button("×", 30); close.Click += delegate { app.Save(); HideNote(); };
        header.Controls.Add(title); header.Controls.Add(add); header.Controls.Add(pin); header.Controls.Add(ball); header.Controls.Add(more); header.Controls.Add(close);
        footer = new Panel { Dock = DockStyle.Bottom, Height = 27, Padding = new Padding(12,0,5,0) };
        status = new Label { Dock = DockStyle.Fill, Text = "自动保存 · Ctrl+N 新建", ForeColor = Color.FromArgb(115,108,83), Font = new Font("Microsoft YaHei UI", 8F), TextAlign = ContentAlignment.MiddleLeft };
        grip = new Label { Dock = DockStyle.Right, Width = 20, Text = "◢", TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(150,140,112), Cursor = Cursors.SizeNWSE };
        footer.Controls.Add(status); footer.Controls.Add(grip);
        Panel body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14,7,12,8) };
        editor = new TextBox { Multiline = true, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill, AcceptsReturn = true, AcceptsTab = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Microsoft YaHei UI", 12F), ForeColor = Color.FromArgb(53,51,43), Text = data.Text ?? "", MaxLength = 0 };
        body.Controls.Add(editor); Controls.Add(body); Controls.Add(footer); Controls.Add(header);
        menu = new ContextMenuStrip();
        menu.Items.Add("新建便签    Ctrl+N", null, delegate { app.Create(null); });
        ToolStripMenuItem locked = new ToolStripMenuItem("锁定位置与大小");
        locked.Click += delegate { Data.Locked = !Data.Locked; RefreshStyle(); app.Changed(); };
        menu.Items.Add(locked);
        ToolStripMenuItem colors = new ToolStripMenuItem("便签颜色");
        string[] names = { "暖黄", "浅绿", "浅蓝", "淡粉" };
        for (int i=0; i<names.Length; i++) { int index = i; colors.DropDownItems.Add(names[i], null, delegate { Data.Style = "classic"; Data.ColorIndex = index; RefreshStyle(); app.Changed(); }); }
        menu.Items.Add(colors);
        ToolStripMenuItem styles = new ToolStripMenuItem("便签样式");
        string[] styleNames = { "经典纸条", "极简白", "蓝紫像素" };
        string[] styleKeys = { "classic", "minimal", "pixel" };
        for (int i=0; i<styleKeys.Length; i++) {
            string key = styleKeys[i];
            ToolStripMenuItem choice = new ToolStripMenuItem(styleNames[i]);
            choice.Click += delegate { Data.Style = key; RefreshStyle(); app.Changed(); };
            styles.DropDownItems.Add(choice);
        }
        menu.Items.Add(styles);
        menu.Items.Add("缩成悬浮球", null, delegate { Collapse(); });
        menu.Items.Add("显示所有便签", null, delegate { app.ShowAll(); });
        menu.Items.Add("收起这张（保留内容）", null, delegate { app.Save(); HideNote(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("删除这张便签…", null, delegate { app.Delete(this); });
        menu.Opening += delegate {
            locked.Checked = Data.Locked;
            for (int i=0; i<styleKeys.Length; i++) ((ToolStripMenuItem)styles.DropDownItems[i]).Checked = Data.Style == styleKeys[i];
        };
        header.Paint += delegate(object sender, PaintEventArgs e) {
            if (Data.Style != "pixel") return;
            using (Brush dots = new SolidBrush(Color.FromArgb(81,90,165)))
                for (int x=4;x<header.Width;x+=8) for (int y=4;y<header.Height;y+=8) e.Graphics.FillRectangle(dots,x,y,2,2);
        };
        more.Click += delegate { menu.Show(more, new Point(0, more.Height)); };
        title.MouseDown += Drag; header.MouseDown += Drag;
        grip.MouseDown += delegate(object sender, MouseEventArgs e) { if (!Data.Locked && e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)17, IntPtr.Zero); } };
        editor.TextChanged += delegate { Data.Text = editor.Text; app.Changed(); };
        LocationChanged += delegate { CaptureBounds(); }; SizeChanged += delegate { CaptureBounds(); };
        Deactivate += delegate { app.Save(); };
        FormClosing += delegate(object sender, FormClosingEventArgs e) { app.Save(); if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; HideNote(); } };
        KeyDown += delegate(object sender, KeyEventArgs e) {
            if (e.Control && e.KeyCode == Keys.N) { app.Create(null); e.SuppressKeyPress = true; }
            if (e.Control && e.KeyCode == Keys.S) { app.Save(); e.SuppressKeyPress = true; }
        };
        EnsureVisible(); RefreshStyle(); ready = true; CaptureBounds();
    }
    Button Button(string text, int width) {
        Button button = new Button { Text = text, Dock = DockStyle.Right, Width = width, FlatStyle = FlatStyle.Flat, TabStop = false, Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0; return button;
    }
    void Drag(object sender, MouseEventArgs e) {
        if (!Data.Locked && e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); }
    }
    void CaptureBounds() { if (!ready) return; Data.X = Left; Data.Y = Top; Data.Width = Width; Data.Height = Height; app.Changed(); }
    internal void EnsureVisible() {
        Rectangle area = Screen.FromRectangle(Bounds).WorkingArea;
        Size = new Size(Math.Min(Width,area.Width), Math.Min(Height,area.Height));
        Location = new Point(Math.Max(area.Left, Math.Min(Left,area.Right-Width)), Math.Max(area.Top, Math.Min(Top,area.Bottom-Height)));
    }
    void RefreshStyle() {
        Color color = NoteColor;
        Color ink = Data.Style == "pixel" ? Color.FromArgb(186,191,255) : Color.FromArgb(53,51,43);
        BackColor = color; editor.BackColor = color;
        header.BackColor = ControlPaint.Dark(color, 0.03F); footer.BackColor = color;
        ForeColor = editor.ForeColor = title.ForeColor = status.ForeColor = grip.ForeColor = ink;
        foreach (Control control in header.Controls) control.ForeColor = ink;
        Font nextFont = new Font(Data.Style == "pixel" ? "Consolas" : "Microsoft YaHei UI", 12F);
        Font previousFont = editor.Font; editor.Font = nextFont; previousFont.Dispose();
        Padding = new Padding(Data.Style == "pixel" ? 2 : 1);
        if (bubble != null) { bubble.TopMost = Data.Pinned; bubble.Invalidate(); }
        header.Invalidate();
        TopMost = Data.Pinned; pin.Text = Data.Pinned ? "已置顶" : "置顶";
        title.Text = Data.Locked ? "Sticky · 锁定" : "Sticky";
        title.Cursor = header.Cursor = Data.Locked ? Cursors.Default : Cursors.SizeAll;
        grip.Visible = !Data.Locked;
    }
    internal void Collapse() {
        Data.Collapsed = true;
        if (bubble == null) bubble = new BubbleWindow(this);
        bubble.TopMost = Data.Pinned; bubble.EnsureVisible(); bubble.Show(); Hide(); app.Changed();
    }
    internal void Expand() { if (bubble != null) bubble.Hide(); Data.Collapsed = false; EnsureVisible(); Show(); Activate(); app.Changed(); }
    internal void HideNote() { if (bubble != null) bubble.Hide(); Hide(); }
    protected override void WndProc(ref Message m) {
        if (Data != null && Data.Locked && m.Msg == 0x112) {
            long command = m.WParam.ToInt64() & 0xFFF0;
            if (command == 0xF010 || command == 0xF000) return;
        }
        base.WndProc(ref m);
    }
    protected override void Dispose(bool disposing) { if (disposing) { if (menu != null) menu.Dispose(); tips.Dispose(); if (bubble != null) bubble.Dispose(); } base.Dispose(disposing); }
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
        AccessibleName = "展开 Sticky 便签"; Cursor = Cursors.Hand;
        menu = new ContextMenuStrip();
        menu.Items.Add("展开便签", null, delegate { note.Expand(); });
        menu.Items.Add("关闭（保留内容）", null, delegate { note.app.Save(); note.HideNote(); });
        menu.Items.Add("删除便签…", null, delegate { note.app.Delete(note); });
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
        bool pixel = note.Data.Style == "pixel";
        e.Graphics.SmoothingMode = pixel ? System.Drawing.Drawing2D.SmoothingMode.None : System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Color ink = pixel ? Color.FromArgb(164,171,255) : Color.FromArgb(64,68,74);
        using (Brush fill = new SolidBrush(note.NoteColor))
        using (Pen pen = new Pen(ink, pixel ? 2 : 1.5F)) {
            if (pixel) { e.Graphics.FillRectangle(fill,4,4,39,39); e.Graphics.DrawRectangle(pen,4,4,39,39); }
            else { e.Graphics.FillEllipse(fill,4,4,39,39); e.Graphics.DrawEllipse(pen,4,4,39,39); }
            e.Graphics.DrawRectangle(pen,16,13,16,22);
            for (int i=0;i<3;i++) e.Graphics.DrawLine(pen,20,19+i*5,i==2?25:28,19+i*5);
        }
    }
    protected override void Dispose(bool disposing) { if (disposing) menu.Dispose(); base.Dispose(disposing); }
}
