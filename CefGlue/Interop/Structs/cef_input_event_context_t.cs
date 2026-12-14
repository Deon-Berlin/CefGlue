namespace Xilium.CefGlue.Interop
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential, Pack = libcef.ALIGN)]
    internal unsafe struct cef_input_event_context_t
    {
        public static readonly int Size = Marshal.SizeOf(typeof(cef_input_event_context_t));

        public UIntPtr size;
        public int focus_on_editable_field;
        public IntPtr os_event;
    }
}
