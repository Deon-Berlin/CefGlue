namespace Xilium.CefGlue.Interop
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential, Pack = libcef.ALIGN)]
    internal unsafe struct cef_wheel_input_event_t
    {
        public static readonly int Size = Marshal.SizeOf(typeof(cef_wheel_input_event_t));

        public UIntPtr size;
        public CefEventFlags modifiers;
        public long timestamp;
        public float x;
        public float y;
        public float screen_x;
        public float screen_y;
        public float delta_x;
        public float delta_y;
        public float wheel_ticks_x;
        public float wheel_ticks_y;
        public CefGestureScrollUnits delta_units;
        public CefWheelEventPhase phase;
        public CefWheelEventPhase momentum_phase;
        public int rails_mode;
        public float acceleration_ratio_x;
        public float acceleration_ratio_y;
    }
}
