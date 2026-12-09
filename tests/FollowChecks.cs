using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

class FollowChecks {
    static void Check(bool value,string message) { if(!value) throw new Exception(message); }
    static void Pump(int milliseconds) { var clock=Stopwatch.StartNew(); while(clock.ElapsedMilliseconds<milliseconds) { Application.DoEvents(); Thread.Sleep(10); } }
    [STAThread] static void Main(string[] args) { try { Run(args); } catch(Exception e) { Console.WriteLine(e.GetType().Name+": "+e.Message); Environment.ExitCode=1; } } static void Run(string[] args) {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        Application.EnableVisualStyles();
        if(args.Length>0 && args[0]=="host") {
            var form=new Form { Text="Sticky test target",StartPosition=FormStartPosition.Manual,Bounds=new Rectangle(100,100,600,400) };
            var timer=new System.Windows.Forms.Timer { Interval=40 };
            Form second=null;
            string last="";
            timer.Tick+=delegate {
                string command=""; try { command=File.ReadAllText(args[1]); } catch { }
                if(command==last) return; last=command;
                if(command=="move") form.Location=new Point(200,180);
                if(command=="minimize") form.WindowState=FormWindowState.Minimized;
                if(command=="restore") form.WindowState=FormWindowState.Normal;
                if(command=="second") { second=new Form { Text="Second test window",StartPosition=FormStartPosition.Manual,Bounds=new Rectangle(400,300,500,400) }; second.Show(); second.Activate(); }
                if(command=="close") form.Close();
            };
            timer.Start(); Application.Run(form); timer.Dispose(); return;
        }
        string signal=Path.Combine(Environment.GetEnvironmentVariable("STICKY_DATA_DIRECTORY"),"target-command");
        Process host=null; NotesApp owner=null;
        try {
            host=Process.Start(new ProcessStartInfo(Application.ExecutablePath,"host \""+signal+"\"") { UseShellExecute=false });
            var ready=Stopwatch.StartNew();
            do { Pump(100); host.Refresh(); } while(!host.HasExited && host.MainWindowHandle==IntPtr.Zero && ready.ElapsedMilliseconds<10000);
            Check(host.MainWindowHandle!=IntPtr.Zero,"Target window missing");
            owner=new NotesApp(false);
            var note=owner.Windows[0]; note.Expand(); note.Activate(); Pump(100);
            var follow=new WindowFollower(note,false); note.follower=follow;
            Check(follow.Attach(host.MainWindowHandle),"Attach failed");
            follow.PollForTest(); Point initial=note.Location; Size size=note.Size;
            File.WriteAllText(signal,"move"); Pump(300); follow.PollForTest();
            Check(note.Left==initial.X+100 && note.Top==initial.Y+80,"Did not follow target delta: initial="+initial+", now="+note.Location+", hidden="+note.FollowingHidden);
            Check(note.Size==size,"Follow resized the note");
            note.Location=new Point(note.Left+25,note.Top+35); follow.UpdateOffset();
            Point adjusted=note.Location; follow.PollForTest(); Check(note.Location==adjusted,"Manual offset was lost");
            File.WriteAllText(signal,"minimize"); Pump(300); follow.PollForTest(); Check(!note.Visible,"Minimized target did not hide note");
            File.WriteAllText(signal,"restore"); Pump(300); follow.PollForTest(); Check(note.Visible,"Restored target did not reveal note");
            note.HideNote(); Pump(150); Check(!note.Visible && note.FollowSuspended,"Manual hide was ignored");
            note.Expand(); Pump(150); Check(!note.FollowSuspended,"Expand did not resume follow");
            note.DockTo("left"); Check(note.follower==null && note.Data.EdgeDock=="left","Docking did not detach target");
            note.DetachEdge(); follow=new WindowFollower(note,true); note.follower=follow;
            Check(follow.Attach(host.MainWindowHandle),"App binding failed");
            File.WriteAllText(signal,"second"); Pump(500); follow.PollForTest();
            Check(note.Left==400+500-note.Width-12 && note.Top==312,"App mode did not follow its next focused window");
            File.WriteAllText(signal,"close"); host.WaitForExit(5000); Pump(300);
            Check(note.follower==null,"Exited target retained stale identity");
            Console.WriteLine("PASS: native target follow, resize preservation, manual offset, minimize/restore, manual hide/resume, docking detaches and process exit cleanup");
            foreach(var window in owner.Windows) window.Dispose();
        } finally { if(host!=null) { if(!host.HasExited) host.Kill(); host.Dispose(); } }
    }
}
