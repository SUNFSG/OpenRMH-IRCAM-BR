using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

public static partial class IRCAMBrasil {
    // Keep the driver and OpenGL calls on their original STA / UI thread.
    // Delay only the automatic startup until WinForms has painted the window.
    public static void ScheduleStartup(Form owner, Action run) {
        var delay = new System.Windows.Forms.Timer {Interval=350};
        FormClosedEventHandler closed = null;
        closed = delegate { delay.Stop(); delay.Dispose(); };
        owner.FormClosed += closed;
        delay.Tick += delegate {
            delay.Stop(); delay.Dispose(); owner.FormClosed -= closed;
            if(owner.IsDisposed || owner.Disposing) return;
            owner.Refresh();
            run();
        };
        delay.Start();
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PaintMessage {
        public IntPtr hwnd;
        public uint message;
        public UIntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public int x,y;
        public uint privateData;
    }
    [DllImport("user32.dll")]
    static extern bool PeekMessage(out PaintMessage msg,IntPtr hwnd,uint min,uint max,uint remove);
    [DllImport("user32.dll")]
    static extern IntPtr DispatchMessage(ref PaintMessage msg);
    static bool painting;
    public static void PaintPending() {
        // No Application.DoEvents: no queued clicks, close, shortcuts or timers
        // are dispatched while camera state / shutter operations are incomplete.
        if(painting || logBox==null || logBox.IsDisposed || logBox.InvokeRequired ||
           Environment.OSVersion.Platform!=PlatformID.Win32NT)return;
        painting=true;
        try{
            PaintMessage msg;
            for(int n=0;n<64 && PeekMessage(out msg,IntPtr.Zero,0x000F,0x000F,1);n++)
                DispatchMessage(ref msg);
        }finally{painting=false;}
    }
    public static void CameraWait(int milliseconds) {
        if(milliseconds<=0 || logBox==null || logBox.InvokeRequired ||
           Environment.OSVersion.Platform!=PlatformID.Win32NT){
            Thread.Sleep(milliseconds);return;
        }
        var watch=Stopwatch.StartNew();
        // Maintain the full minimum hardware settling delay, but allow repainting.
        while(watch.ElapsedMilliseconds<milliseconds){
            PaintPending();
            int remaining=milliseconds-(int)Math.Min(milliseconds,watch.ElapsedMilliseconds);
            if(remaining>0)Thread.Sleep(Math.Min(20,remaining));
        }
        PaintPending();
    }
}
