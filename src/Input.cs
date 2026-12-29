using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
static class TapInput {
    [StructLayout(LayoutKind.Sequential)]
    struct Device {
        public ushort usagePage, usage;
        public uint flags;
        public IntPtr target;
    }
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool RegisterRawInputDevices(Device[] devices, uint count, uint size);
    // RAWINPUTHEADER followed by the larger of RAWMOUSE and RAWKEYBOARD.
    // A blittable stack buffer avoids a heap allocation on every mouse move.
    [StructLayout(LayoutKind.Explicit, Size=24)]
    struct Payload {
        [FieldOffset(0)] public ushort scan;
        [FieldOffset(2)] public ushort keyFlags;
        [FieldOffset(4)] public ushort mouseButtons;
        [FieldOffset(6)] public short wheel;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Packet {
        public uint type, size;
        public IntPtr device, param;
        public Payload body;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct ScreenPoint { public int x, y; }
    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr input, uint cmd, out Packet data, ref uint size, uint header);
    [DllImport("user32.dll")]
    static extern uint GetMessagePos();
    [DllImport("user32.dll")]
    static extern IntPtr WindowFromPoint(ScreenPoint point);
    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
    static readonly uint ownProcess = (uint)Process.GetCurrentProcess().Id;
    [StructLayout(LayoutKind.Sequential)]
    struct GuiInfo {
        public int size,flags;
        public IntPtr active,focus,capture,menu,move,caret;
        public int left,top,right,bottom;
    }
    [DllImport("user32.dll")]
    static extern bool GetGUIThreadInfo(uint thread,ref GuiInfo info);
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
    static extern int GetWindowLong(IntPtr window,int index);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern int GetClassName(IntPtr window,System.Text.StringBuilder name,int capacity);
    // ES_PASSWORD only covers standard Windows edit controls. Web and custom
    // fields may have no such flag. Never query a control's text or value.
    static bool PrivateEdit() {
        var info=new GuiInfo {size=Marshal.SizeOf(typeof(GuiInfo))};
        if(!GetGUIThreadInfo(0,ref info) || info.focus==IntPtr.Zero)return true;
        return IsPassword(info.focus);
    }
    internal static bool IsPassword(IntPtr focus) {
        if((GetWindowLong(focus,-16)&0x20)==0)return false;
        var name=new System.Text.StringBuilder(64);
        GetClassName(focus,name,name.Capacity);
        string kind=name.ToString();
        return kind.IndexOf("EDIT.",StringComparison.OrdinalIgnoreCase)>=0 ||
            kind.Equals("Edit",StringComparison.OrdinalIgnoreCase) ||
            kind.StartsWith("RichEdit",StringComparison.OrdinalIgnoreCase);
    }

    public const int Message = 0xff; // WM_INPUT
    public static bool Listen(IntPtr window) {
        Device keyboard = new Device { usagePage = 1, usage = 6,
            flags = window == IntPtr.Zero ? 1u : 0x100u, target = window };
        Device mouse = keyboard;
        mouse.usage = 2;
        return RegisterRawInputDevices(new[] { keyboard, mouse }, 2, (uint)Marshal.SizeOf(keyboard));
    }
    static bool OverPet() {
        uint p = GetMessagePos(), process;
        var point = new ScreenPoint { x = (short)p, y = (short)(p >> 16) };
        GetWindowThreadProcessId(WindowFromPoint(point), out process);
        return process == ownProcess;
    }
    public static bool Read(IntPtr input,Motion pose,Routine routine) {
        uint header=(uint)(8+2*IntPtr.Size),size=header+24;
        Packet packet;
        uint read=GetRawInputData(input,0x10000003,out packet,ref size,header);
        if(read==header+16 && packet.type==1) {
            routine.Key(packet.body.scan,packet.body.keyFlags,DateTime.Today);
            if((packet.body.keyFlags & 1)!=0)return false;
            bool conceal=pose.ShowKeys && PrivateEdit();
            if(conceal)pose.ClearKeys();
            pose.Type(pose.ShowKeys && !conceal?KeyFace.Locate(packet.body.scan,(packet.body.keyFlags & 2)!=0):null);
            return true;
        } else if(read==header+24 && packet.type==0) {
            int buttons=packet.body.mouseButtons;
            if((buttons & 0x155)!=0)routine.Mouse(buttons,DateTime.Today);
            if((buttons & 0x155)!=0 && !OverPet())pose.Click((buttons & 4)!=0);
            if((buttons & 0xC00)!=0)pose.Scroll(packet.body.wheel<0);
            return true;
        }
        return false;
    }
}
