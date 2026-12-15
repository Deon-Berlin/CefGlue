namespace Xilium.CefGlue
{
    using System;
    using Xilium.CefGlue.Interop;

    /// <summary>
    /// Portable mouse snapshot. Positions are floating point DIPs relative to the
    /// target widget and screen, respectively. Values retain Blink semantics. When
    /// sending, positions are relative to the browser view; in callbacks they are
    /// relative to the receiving widget after input routing.
    /// </summary>
    public unsafe sealed class CefMouseInputEvent
    {
        /// <summary>
        /// Mouse event type.
        /// </summary>
        public CefMouseInputEventType EventType { get; set; }

        /// <summary>
        /// Combination of modifier flags for keyboard modifiers, lock state, held
        /// mouse buttons, and event-source attributes. Held-button flags describe the
        /// state after a down/up transition; <see cref="Button"/> identifies the
        /// button that changed. Precision-scrolling and scroll-by-page flags are not
        /// valid for mouse input.
        /// </summary>
        public CefEventFlags Modifiers { get; set; }

        /// <summary>
        /// Monotonic microseconds in this process. Zero means the send time, and
        /// negative values are invalid. This is a process-local monotonic timestamp,
        /// not a wall-clock time.
        /// </summary>
        public long Timestamp { get; set; }

        /// <summary>
        /// Horizontal position in DIPs.
        /// </summary>
        public float X { get; set; }

        /// <summary>
        /// Vertical position in DIPs.
        /// </summary>
        public float Y { get; set; }

        /// <summary>
        /// Horizontal screen position in DIPs, relative to the desktop origin.
        /// </summary>
        public float ScreenX { get; set; }

        /// <summary>
        /// Vertical screen position in DIPs, relative to the desktop origin.
        /// </summary>
        public float ScreenY { get; set; }

        /// <summary>
        /// Changed button for Down/Up events, or a held button for movement events.
        /// Use <see cref="CefMouseButtonType.None"/> when no button applies. If
        /// several buttons are held, this identifies one of them;
        /// <see cref="Modifiers"/> carries the complete held-button state.
        /// Defaults to <see cref="CefMouseButtonType.None"/>.
        /// </summary>
        public CefMouseButtonType Button { get; set; } = CefMouseButtonType.None;

        /// <summary>
        /// Number of consecutive clicks associated with the event: 1 for a single
        /// click, 2 for a double click, and so on. Must be nonnegative. Use zero for
        /// events without a click count.
        /// </summary>
        public int ClickCount { get; set; }

        /// <summary>
        /// Device classification of the pointer. Use
        /// <see cref="CefPointerType.Unknown"/> when unavailable, which is the
        /// default.
        /// </summary>
        public CefPointerType PointerType { get; set; } = CefPointerType.Unknown;

        /// <summary>
        /// Identifier of the pointer that produced the event. Preserve it for related
        /// events from the same pointer. Blink uses <see cref="int.MaxValue"/> for the
        /// ordinary mouse pointer, which is the default.
        /// </summary>
        public int PointerId { get; set; } = int.MaxValue;

        /// <summary>
        /// Normalized contact pressure in [0,1], or NaN if unsupported by the device.
        /// Zero represents no pressure and one represents maximum pressure.
        /// </summary>
        public float Pressure { get; set; }

        /// <summary>
        /// Stylus tilt from the surface normal in the X-Z plane, in degrees in
        /// [-90,90]. Positive values tilt to the right. Use zero when unsupported.
        /// </summary>
        public double TiltX { get; set; }

        /// <summary>
        /// Stylus tilt from the surface normal in the Y-Z plane, in degrees in
        /// [-90,90]. Positive values tilt towards the user. Use zero when unsupported.
        /// </summary>
        public double TiltY { get; set; }

        /// <summary>
        /// Normalized barrel pressure in [-1,1]. Zero is the neutral position and is
        /// also used when the device does not support this attribute.
        /// </summary>
        public float TangentialPressure { get; set; }

        /// <summary>
        /// Clockwise stylus rotation around its major axis, in degrees in [0,359].
        /// Use zero when unsupported.
        /// </summary>
        public int Twist { get; set; }

        /// <summary>
        /// Horizontal movement reported by the input source, preserved without
        /// conversion. Raw OS movement uses device units when
        /// <see cref="IsRawMovementEvent"/> is true; otherwise Blink may derive DOM
        /// movement from position changes instead.
        /// </summary>
        public int MovementX { get; set; }

        /// <summary>
        /// Vertical movement reported by the input source. Units and interpretation
        /// follow <see cref="MovementX"/>.
        /// </summary>
        public int MovementY { get; set; }

        /// <summary>
        /// True when <see cref="MovementX"/> and <see cref="MovementY"/> carry raw,
        /// unadjusted OS movement. Raw movement is independent of the DIP positions in
        /// this event.
        /// </summary>
        public bool IsRawMovementEvent { get; set; }

        /// <summary>
        /// Identifier of the physical pen device on platforms that supply one. Use -1
        /// when unavailable, which is the default. This is separate from
        /// <see cref="PointerId"/>, which identifies the pointer in the event stream.
        /// </summary>
        public int DeviceId { get; set; } = -1;

        /// <summary>
        /// Source of a ContextMenu event, using Chromium MenuSourceType values:
        /// 0 none, 1 mouse, 2 keyboard, 3 touch, 4 touch edit menu, 5 long press,
        /// 6 long tap, 7 touch handle, 8 stylus, 9 adjust selection, 10 adjust
        /// selection reset. Use zero for other event types.
        /// </summary>
        public int MenuSourceType { get; set; }

        #region Interop

        internal static CefMouseInputEvent FromNative(cef_mouse_input_event_t* ptr)
        {
            if (ptr == null) throw new ArgumentNullException("ptr");

            return new CefMouseInputEvent
            {
                EventType = ptr->type,
                Modifiers = ptr->modifiers,
                Timestamp = ptr->timestamp,
                X = ptr->x,
                Y = ptr->y,
                ScreenX = ptr->screen_x,
                ScreenY = ptr->screen_y,
                Button = ptr->button,
                ClickCount = ptr->click_count,
                PointerType = ptr->pointer_type,
                PointerId = ptr->pointer_id,
                Pressure = ptr->pressure,
                TiltX = ptr->tilt_x,
                TiltY = ptr->tilt_y,
                TangentialPressure = ptr->tangential_pressure,
                Twist = ptr->twist,
                MovementX = ptr->movement_x,
                MovementY = ptr->movement_y,
                IsRawMovementEvent = ptr->is_raw_movement_event != 0,
                DeviceId = ptr->device_id,
                MenuSourceType = ptr->menu_source_type,
            };
        }

        internal void ToNative(cef_mouse_input_event_t* ptr)
        {
            if (ptr == null) throw new ArgumentNullException("ptr");

            ptr->size = (UIntPtr)cef_mouse_input_event_t.Size;
            ptr->type = EventType;
            ptr->modifiers = Modifiers;
            ptr->timestamp = Timestamp;
            ptr->x = X;
            ptr->y = Y;
            ptr->screen_x = ScreenX;
            ptr->screen_y = ScreenY;
            ptr->button = Button;
            ptr->click_count = ClickCount;
            ptr->pointer_type = PointerType;
            ptr->pointer_id = PointerId;
            ptr->pressure = Pressure;
            ptr->tilt_x = TiltX;
            ptr->tilt_y = TiltY;
            ptr->tangential_pressure = TangentialPressure;
            ptr->twist = Twist;
            ptr->movement_x = MovementX;
            ptr->movement_y = MovementY;
            ptr->is_raw_movement_event = IsRawMovementEvent ? 1 : 0;
            ptr->device_id = DeviceId;
            ptr->menu_source_type = MenuSourceType;
        }

        #endregion
    }
}
