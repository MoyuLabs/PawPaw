using System;
using System.Runtime.InteropServices;

// Only the current peak of the default playback endpoint. No PCM or capture stream.
sealed class Volume : IDisposable {
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class Devices {}
    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Enumerator {
        void EnumAudioEndpoints(int flow,int state,out IntPtr collection);
        void GetDefaultAudioEndpoint(int flow,int role,out Endpoint device);
    }
    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Endpoint {
        void Activate(ref Guid iid,int context,IntPtr args,[MarshalAs(UnmanagedType.IUnknown)] out object result);
    }
    [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Meter {void GetPeakValue(out float peak);}
    Meter meter;
    public bool Start() {
        Dispose();
        Enumerator devices=null;
        Endpoint device=null;
        try {
            devices=(Enumerator)new Devices();
            devices.GetDefaultAudioEndpoint(0,1,out device);
            Guid id=typeof(Meter).GUID;
            object value;
            device.Activate(ref id,23,IntPtr.Zero,out value);
            meter=(Meter)value;return true;
        } catch(COMException){return false;}
        catch(InvalidCastException){return false;}
        finally {
            if(device!=null)Marshal.ReleaseComObject(device);
            if(devices!=null)Marshal.ReleaseComObject(devices);
        }
    }
    public double Read() {
        if(meter==null)return 0;
        try {float peak;meter.GetPeakValue(out peak);return peak;}
        catch(COMException){Dispose();return 0;}
    }
    public void Dispose() {
        if(meter!=null)Marshal.ReleaseComObject(meter);
        meter=null;
    }
}
