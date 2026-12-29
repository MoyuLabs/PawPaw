using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Forms=System.Windows.Forms;

// A visible, per-user Windows Startup shortcut. Never touch an unrelated link.
sealed class AutoLaunch {
    readonly string path;
    readonly string exe=System.Reflection.Assembly.GetExecutingAssembly().Location;
    public AutoLaunch(string folder) {
        if(!String.IsNullOrWhiteSpace(folder))path=Path.Combine(folder,"PawPaw.lnk");
    }
    public bool Enabled {get{return path!=null && File.Exists(path) && Link(false);}}
    bool Link(bool create) {
        object shell=null,shortcut=null;
        try {
            shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
            shortcut=((dynamic)shell).CreateShortcut(path);
            dynamic item=shortcut;
            if(create) {
                item.TargetPath=exe;item.WorkingDirectory=Path.GetDirectoryName(exe);
                item.Description="PawPaw 桌宠";item.Save();
            }
            return String.Equals((string)item.TargetPath,exe,StringComparison.OrdinalIgnoreCase) &&
                String.IsNullOrEmpty((string)item.Arguments);
        } catch(Exception){return false;}
        finally {
            if(shortcut!=null)Marshal.FinalReleaseComObject(shortcut);
            if(shell!=null)Marshal.FinalReleaseComObject(shell);
        }
    }
    public bool Set(bool on) {
        try {
            if(path==null)return false;
            if(File.Exists(path)) {
                if(!Enabled)return false;
                if(!on)File.Delete(path);
            } else if(on) {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if(!Link(true))return false;
            }
            return Enabled==on;
        } catch(Exception){return false;}
    }
}

static class FullScreen {
    [StructLayout(LayoutKind.Sequential)]
    struct Rect {public int left,top,right,bottom;}
    [StructLayout(LayoutKind.Sequential)]
    struct Point {public int x,y;}
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out Rect rect);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Point p);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder name,int cap);
    public static bool Covers(System.Drawing.Rectangle bounds,int x,int y,int width,int height) {
        return x<=bounds.Left+1 && y<=bounds.Top+1 &&
            x+width>=bounds.Right-1 && y+height>=bounds.Bottom-1;
    }
    public static bool Active(IntPtr pet) {
        IntPtr front=GetForegroundWindow();
        if(front==IntPtr.Zero || front==pet || front==GetShellWindow() || IsIconic(front))return false;
        uint app,other;
        GetWindowThreadProcessId(front,out other);GetWindowThreadProcessId(pet,out app);
        if(other==app)return false;
        return CoversMonitor(front,pet);
    }
    internal static bool CoversMonitor(IntPtr front,IntPtr pet) {
        Rect client;var origin=new Point();
        if(!GetClientRect(front,out client) || !ClientToScreen(front,ref origin))return false;
        if(!Covers(Forms.Screen.FromHandle(pet).Bounds,origin.x,origin.y,client.right,client.bottom))return false;
        var name=new StringBuilder(96);
        GetClassName(front,name,name.Capacity);
        switch(name.ToString()) {
            case "Progman":case "WorkerW":case "Shell_TrayWnd":case "Shell_SecondaryTrayWnd":return false;
            default:return true;
        }
    }
}
