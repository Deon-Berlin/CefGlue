//
// This file manually written from cef/include/internal/cef_types.h.
// C API name: cef_mouse_button_type_t.
//
namespace Xilium.CefGlue
{
    /// <summary>
    /// Mouse button types.
    /// </summary>
    public enum CefMouseButtonType
    {
        /// <summary>
        /// No button. Only reported by the CEF 158+ mouse input events.
        /// </summary>
        None = -1,

        Left = 0,
        Middle,
        Right,

        /// <summary>
        /// Only reported by the CEF 158+ mouse input events.
        /// </summary>
        Back = 3,

        /// <summary>
        /// Only reported by the CEF 158+ mouse input events.
        /// </summary>
        Forward = 4,

        /// <summary>
        /// Only reported by the CEF 158+ mouse input events.
        /// </summary>
        Eraser = 5,
    }
}
