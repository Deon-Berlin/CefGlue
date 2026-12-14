namespace Xilium.CefGlue.Interop
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential, Pack = libcef.ALIGN)]
    internal unsafe struct cef_gesture_input_event_t
    {
        public static readonly int Size = Marshal.SizeOf(typeof(cef_gesture_input_event_t));

        public UIntPtr size;
        public CefGestureInputEventType type;
        public CefEventFlags modifiers;
        public long timestamp;
        public float x;
        public float y;
        public float screen_x;
        public float screen_y;
        public CefGestureDevice source_device;
        public CefPointerType primary_pointer_type;
        public uint primary_unique_touch_event_id;
        public uint unique_touch_event_id;
        public int is_source_touch_event_set_blocking;
        public int tap_count;
        public float width;
        public float height;
        public float delta_x;
        public float delta_y;
        public float delta_x_unconstrained;
        public float delta_y_unconstrained;
        public CefGestureScrollUnits delta_units;
        public int inertial_phase;
        public int pointer_count;
        public float scale;
        public float velocity_x;
        public float velocity_y;
        public int target_viewport;
        public int prevent_boosting;
        public int needs_wheel_event;
        public int zoom_disabled;
        public int synthetic;
        public int cursor_control;
    }
}
