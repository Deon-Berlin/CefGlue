//
// This file manually written from cef/include/internal/cef_types_input.h.
// C API name: cef_wheel_event_phase_t.
//
namespace Xilium.CefGlue
{
    using System;

    /// <summary>
    /// Scroll sequence phases. Values are flags and may be combined when the
    /// native input source reports simultaneous transitions.
    /// </summary>
    [Flags]
    public enum CefWheelEventPhase
    {
        None = 0,
        Began = 1 << 0,
        Stationary = 1 << 1,
        Changed = 1 << 2,
        Ended = 1 << 3,
        Cancelled = 1 << 4,
        MayBegin = 1 << 5,
        Blocked = 1 << 6,
    }
}
