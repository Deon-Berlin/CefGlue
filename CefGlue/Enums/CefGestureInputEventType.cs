//
// This file manually written from cef/include/internal/cef_types_input.h.
// C API name: cef_gesture_input_event_type_t.
//
namespace Xilium.CefGlue
{
    /// <summary>
    /// Gesture event types, including distinct show-press and short-press events.
    /// </summary>
    public enum CefGestureInputEventType
    {
        ScrollBegin = 0,
        ScrollEnd,
        ScrollUpdate,
        FlingStart,
        FlingCancel,
        PinchBegin,
        PinchEnd,
        PinchUpdate,
        Begin,
        TapDown,
        ShowPress,
        Tap,
        TapCancel,
        ShortPress,
        LongPress,
        LongTap,
        TwoFingerTap,
        TapUnconfirmed,
        DoubleTap,
        End,
    }
}
