namespace Xilium.CefGlue.Interop
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential, Pack = libcef.ALIGN)]
    internal unsafe struct cef_keyboard_input_event_t
    {
        public static readonly int Size = Marshal.SizeOf(typeof(cef_keyboard_input_event_t));

        public UIntPtr size;
        public CefKeyEventType type;
        public CefEventFlags modifiers;
        public long timestamp;
        public uint dom_code;
        public uint dom_key;
        public int windows_key_code;
        public int is_system_key;
        public fixed ushort text[4];
        public fixed ushort unmodified_text[4];
    }
}
