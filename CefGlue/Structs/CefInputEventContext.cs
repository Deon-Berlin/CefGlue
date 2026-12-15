namespace Xilium.CefGlue
{
    using System;
    using Xilium.CefGlue.Interop;

    /// <summary>
    /// Callback-only input information supplied by CEF.
    /// </summary>
    /// <remarks>
    /// The instance wraps a native structure that is only valid for the duration of
    /// the callback that supplied it; it must not be retained.
    /// </remarks>
    public unsafe sealed class CefInputEventContext
    {
        private cef_input_event_context_t* _ptr;

        internal CefInputEventContext(cef_input_event_context_t* ptr)
        {
            _ptr = ptr;
        }

        internal void Dispose()
        {
            _ptr = null;
        }

        private void ThrowIfDisposed()
        {
            if (_ptr == null) throw new ObjectDisposedException("CefInputEventContext");
        }

        /// <summary>
        /// True if the focus is currently on an editable field on the page. This is
        /// useful for determining if standard key events should be intercepted.
        /// </summary>
        public bool FocusOnEditableField { get { ThrowIfDisposed(); return _ptr->focus_on_editable_field != 0; } }

        /// <summary>
        /// The operating system event message, if any. May be null or refer to a
        /// synthesized event for injected input. It is borrowed for the duration of
        /// the callback and must not be retained.
        /// </summary>
        public IntPtr OsEvent { get { ThrowIfDisposed(); return _ptr->os_event; } }
    }
}
