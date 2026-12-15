namespace Xilium.CefGlue.Interop
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential, Pack = libcef.ALIGN)]
    internal unsafe struct cef_mouse_input_event_t
    {
        public static readonly int Size = Marshal.SizeOf(typeof(cef_mouse_input_event_t));

        public UIntPtr size;
        public CefMouseInputEventType type;
        public CefEventFlags modifiers;
        public long timestamp;
        public float x;
        public float y;
        public float screen_x;
        public float screen_y;
        public CefMouseButtonType button;
        public int click_count;
        public CefPointerType pointer_type;
        public int pointer_id;
        public float pressure;
        public double tilt_x;
        public double tilt_y;
        public float tangential_pressure;
        public int twist;
        public int movement_x;
        public int movement_y;
        public int is_raw_movement_event;
        public int device_id;
        public int menu_source_type;
    }
}
