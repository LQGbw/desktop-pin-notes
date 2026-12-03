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
}
public class NoteStore { public List<NoteData> Notes = new List<NoteData>(); }

static class Program {
    [STAThread] static void Main() {
        bool first;
        using (Mutex mutex = new Mutex(true, "Local\\DesktopNotes.TextNotes.V1", out first)) {
            if (!first) { MessageBox.Show("便签已经运行，请在任务栏右下角的托盘里找到黄色便签图标。", "桌面便签"); return; }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NotesApp());
        }
    }
}

class NotesApp : ApplicationContext {
    internal readonly List<NoteWindow> Windows = new List<NoteWindow>();
    readonly string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DesktopNotes");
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
        tray.Text = "桌面便签 · 双击显示全部";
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
            MessageBox.Show("便签数据无法读取。将尝试恢复上一次保存的备份；原文件会尽可能保留。", "桌面便签");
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
        Windows.Add(window); window.Show(); Changed();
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
            if (!warned) { warned = true; MessageBox.Show("保存失败，内容仍在当前窗口中。请不要退出，检查磁盘空间及文件权限。\n\n" + error.Message, "桌面便签"); }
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
    internal void ShowAll() { foreach (NoteWindow window in Windows) { window.EnsureVisible(); window.Show(); } if (Windows.Count > 0) Windows[Windows.Count-1].Activate(); }
    void HideAll() { Save(); foreach (NoteWindow window in Windows) window.Hide(); }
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
    readonly NotesApp app;
    readonly TextBox editor;
    readonly Panel header, footer;
    readonly Label title, status, grip;
    readonly Button pin;
    readonly ContextMenuStrip menu;
    bool ready;
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
    internal NoteWindow(NotesApp owner, NoteData data) {
        app = owner; Data = data;
        Text = "桌面便签"; FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual; MinimumSize = new Size(260,180);
        Bounds = new Rectangle(data.X, data.Y, Math.Max(260,data.Width), Math.Max(180,data.Height));
        ShowInTaskbar = false; Font = new Font("Microsoft YaHei UI", 10F);
        Padding = new Padding(1); KeyPreview = true;
        header = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10,0,4,0) };
        title = new Label { Text = "便签", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        Button add = Button("＋", 34); add.Click += delegate { app.Create(null); };
        pin = Button("已置顶", 64); pin.Click += delegate { Data.Pinned = !Data.Pinned; RefreshStyle(); app.Changed(); };
        Button more = Button("···", 34);
        Button close = Button("×", 30); close.Click += delegate { app.Save(); Hide(); };
        header.Controls.Add(title); header.Controls.Add(add); header.Controls.Add(pin); header.Controls.Add(more); header.Controls.Add(close);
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
        for (int i=0; i<names.Length; i++) { int index = i; colors.DropDownItems.Add(names[i], null, delegate { Data.ColorIndex = index; RefreshStyle(); app.Changed(); }); }
        menu.Items.Add(colors);
        menu.Items.Add("显示所有便签", null, delegate { app.ShowAll(); });
        menu.Items.Add("收起这张（保留内容）", null, delegate { app.Save(); Hide(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("删除这张便签…", null, delegate { app.Delete(this); });
        menu.Opening += delegate { locked.Checked = Data.Locked; };
        more.Click += delegate { menu.Show(more, new Point(0, more.Height)); };
        title.MouseDown += Drag; header.MouseDown += Drag;
        grip.MouseDown += delegate(object sender, MouseEventArgs e) { if (!Data.Locked && e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)17, IntPtr.Zero); } };
        editor.TextChanged += delegate { Data.Text = editor.Text; app.Changed(); };
        LocationChanged += delegate { CaptureBounds(); }; SizeChanged += delegate { CaptureBounds(); };
        Deactivate += delegate { app.Save(); };
        FormClosing += delegate(object sender, FormClosingEventArgs e) { app.Save(); if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } };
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
        Color color = NotesApp.Colors[Math.Max(0,Math.Min(3,Data.ColorIndex))];
        BackColor = color; editor.BackColor = color;
        header.BackColor = ControlPaint.Dark(color, 0.03F); footer.BackColor = color;
        TopMost = Data.Pinned; pin.Text = Data.Pinned ? "已置顶" : "置顶";
        title.Text = Data.Locked ? "便签 · 已锁定" : "便签";
        title.Cursor = header.Cursor = Data.Locked ? Cursors.Default : Cursors.SizeAll;
        grip.Visible = !Data.Locked;
    }
    protected override void WndProc(ref Message m) {
        if (Data != null && Data.Locked && m.Msg == 0x112) {
            long command = m.WParam.ToInt64() & 0xFFF0;
            if (command == 0xF010 || command == 0xF000) return;
        }
        base.WndProc(ref m);
    }
    protected override void Dispose(bool disposing) { if (disposing && menu != null) menu.Dispose(); base.Dispose(disposing); }
}
