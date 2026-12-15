namespace Xilium.CefGlue
{
    using System;
    using Xilium.CefGlue.Interop;

    /// <summary>
    /// Implement this interface to handle portable input events. The methods of this
    /// class will be called on the UI thread. Keyboard callbacks run before the
    /// corresponding CefKeyboardHandler callbacks.
    /// </summary>
    public abstract unsafe partial class CefInputHandler
    {
        private int on_pre_keyboard_event(cef_input_handler_t* self, cef_browser_t* browser, cef_keyboard_input_event_t* @event, cef_input_event_context_t* context, int* is_keyboard_shortcut)
        {
            CheckSelf(self);

            var m_browser = CefBrowser.FromNative(browser);
            var m_event = CefKeyboardInputEvent.FromNative(@event);
            var m_context = new CefInputEventContext(context);

            // CEF documents |is_keyboard_shortcut| as initially false, and the managed
            // callback assigns it unconditionally.
            bool m_is_keyboard_shortcut;
            bool result;
            try
            {
                result = OnPreKeyboardEvent(m_browser, m_event, m_context, out m_is_keyboard_shortcut);
            }
            finally
            {
                m_context.Dispose();
            }

            *is_keyboard_shortcut = m_is_keyboard_shortcut ? 1 : 0;

            return result ? 1 : 0;
        }

        /// <summary>
        /// Called before keyboard input is offered to the renderer. Return true to
        /// consume the event. To classify it as an application shortcut for
        /// OnKeyboardEvent, set |isKeyboardShortcut| to true and return false.
        /// Otherwise, return false to try CefKeyboardHandler.OnPreKeyEvent (if
        /// provided) before continuing normal processing.
        /// Returning true for RawKeyDown causes Chromium to suppress subsequent Char
        /// and KeyUp events until the next key down.
        /// </summary>
        protected virtual bool OnPreKeyboardEvent(CefBrowser browser, CefKeyboardInputEvent keyboardEvent, CefInputEventContext context, out bool isKeyboardShortcut)
        {
            isKeyboardShortcut = false;
            return false;
        }


        private int on_keyboard_event(cef_input_handler_t* self, cef_browser_t* browser, cef_keyboard_input_event_t* @event, cef_input_event_context_t* context)
        {
            CheckSelf(self);

            var m_browser = CefBrowser.FromNative(browser);
            var m_event = CefKeyboardInputEvent.FromNative(@event);
            var m_context = new CefInputEventContext(context);

            try
            {
                return OnKeyboardEvent(m_browser, m_event, m_context) ? 1 : 0;
            }
            finally
            {
                m_context.Dispose();
            }
        }

        /// <summary>
        /// Called for keyboard events left unhandled by the renderer. Return true to
        /// consume the event or false to try CefKeyboardHandler.OnKeyEvent (if
        /// provided) before allowing normal platform fallback.
        /// This is not an observer for every submitted event, and a complete
        /// down/character/up callback sequence must not be assumed.
        /// </summary>
        protected virtual bool OnKeyboardEvent(CefBrowser browser, CefKeyboardInputEvent keyboardEvent, CefInputEventContext context)
        {
            return false;
        }


        private int on_pre_mouse_event(cef_input_handler_t* self, cef_browser_t* browser, cef_mouse_input_event_t* @event)
        {
            CheckSelf(self);

            var m_browser = CefBrowser.FromNative(browser);
            var m_event = CefMouseInputEvent.FromNative(@event);

            return OnPreMouseEvent(m_browser, m_event) ? 1 : 0;
        }

        /// <summary>
        /// Called before a mouse event is offered to the renderer. Return true to
        /// consume the event or false to continue normal processing. Wheel events are
        /// not delivered here. If consuming a down event, also consume its
        /// corresponding up event to preserve a coherent event stream. Keep handling
        /// simple and defer complex work to avoid re-entrancy.
        /// </summary>
        protected virtual bool OnPreMouseEvent(CefBrowser browser, CefMouseInputEvent mouseEvent)
        {
            return false;
        }


        private int on_pre_gesture_event(cef_input_handler_t* self, cef_browser_t* browser, cef_gesture_input_event_t* @event)
        {
            CheckSelf(self);

            var m_browser = CefBrowser.FromNative(browser);
            var m_event = CefGestureInputEvent.FromNative(@event);

            return OnPreGestureEvent(m_browser, m_event) ? 1 : 0;
        }

        /// <summary>
        /// Called before a gesture event is offered to the renderer. Return true to
        /// consume the event or false to continue normal processing. This is a handling
        /// opportunity, not notification of every submitted gesture. Preserve coherent
        /// gesture sequences when consuming events and defer complex work to avoid
        /// re-entrancy.
        /// </summary>
        protected virtual bool OnPreGestureEvent(CefBrowser browser, CefGestureInputEvent gestureEvent)
        {
            return false;
        }
    }
}
