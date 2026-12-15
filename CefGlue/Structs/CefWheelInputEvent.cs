namespace Xilium.CefGlue
{
    using System;
    using Xilium.CefGlue.Interop;

    /// <summary>
    /// Portable wheel snapshot. Wheel input is a separate event family from mouse
    /// input and is not offered to <see cref="CefInputHandler"/>; it is only sent with
    /// <see cref="CefBrowserHost.SendWheelEvent"/>. Positions are floating point DIPs
    /// relative to the browser view.
    /// </summary>
    public unsafe sealed class CefWheelInputEvent
    {
        /// <summary>
        /// Combination of modifier flags for keyboard modifiers, lock state, held
        /// mouse buttons, and event-source attributes. Specify scrolling units with
        /// <see cref="DeltaUnits"/> rather than the scrolling modifier flags.
        /// </summary>
        public CefEventFlags Modifiers { get; set; }

        /// <summary>
        /// Monotonic microseconds in this process. Zero means the send time, and
        /// negative values are invalid. This is a process-local monotonic timestamp,
        /// not a wall-clock time.
        /// </summary>
        public long Timestamp { get; set; }

        /// <summary>
        /// Horizontal position in DIPs, relative to the left edge of the browser view.
        /// </summary>
        public float X { get; set; }

        /// <summary>
        /// Vertical position in DIPs, relative to the top edge of the browser view.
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
        /// Horizontal scroll amount in <see cref="DeltaUnits"/>. Preserve fractional
        /// values for high-resolution wheels and trackpads.
        /// </summary>
        public float DeltaX { get; set; }

        /// <summary>
        /// Vertical scroll amount in <see cref="DeltaUnits"/>.
        /// </summary>
        public float DeltaY { get; set; }

        /// <summary>
        /// Horizontal wheel rotation in ticks, independent of <see cref="DeltaX"/>. A
        /// typical wheel detent is one tick; trackpads may report fractional ticks.
        /// </summary>
        public float WheelTicksX { get; set; }

        /// <summary>
        /// Vertical wheel rotation in ticks, independent of <see cref="DeltaY"/>.
        /// </summary>
        public float WheelTicksY { get; set; }

        /// <summary>
        /// Scroll units, sharing the gesture granularity constants. Only
        /// <see cref="CefGestureScrollUnits.PrecisePixel"/>,
        /// <see cref="CefGestureScrollUnits.Pixel"/> and
        /// <see cref="CefGestureScrollUnits.Page"/> are supported.
        /// </summary>
        public CefGestureScrollUnits DeltaUnits { get; set; }

        /// <summary>
        /// Phase of direct scrolling. Use <see cref="CefWheelEventPhase.None"/> for a
        /// discrete mouse wheel or when phase information is unavailable.
        /// <see cref="CefWheelEventPhase.Blocked"/> is not valid here.
        /// </summary>
        public CefWheelEventPhase Phase { get; set; }

        /// <summary>
        /// Phase of inertial scrolling after contact ends.
        /// <see cref="CefWheelEventPhase.Blocked"/> indicates that momentum will not
        /// follow. Use <see cref="CefWheelEventPhase.None"/> when unavailable. Send
        /// coherent begin/update/end transitions when providing phase information.
        /// </summary>
        public CefWheelEventPhase MomentumPhase { get; set; }

        /// <summary>
        /// Axis constraint: 0 for free scrolling, 1 for horizontal, 2 for vertical.
        /// </summary>
        public int RailsMode { get; set; }

        /// <summary>
        /// Horizontal acceleration ratio applied by the input source. Positive values
        /// are preserved; zero means unspecified and uses a ratio of one.
        /// </summary>
        public float AccelerationRatioX { get; set; }

        /// <summary>
        /// Vertical acceleration ratio. Same semantics as
        /// <see cref="AccelerationRatioX"/>.
        /// </summary>
        public float AccelerationRatioY { get; set; }

        #region Interop

        internal void ToNative(cef_wheel_input_event_t* ptr)
        {
            if (ptr == null) throw new ArgumentNullException("ptr");

            ptr->size = (UIntPtr)cef_wheel_input_event_t.Size;
            ptr->modifiers = Modifiers;
            ptr->timestamp = Timestamp;
            ptr->x = X;
            ptr->y = Y;
            ptr->screen_x = ScreenX;
            ptr->screen_y = ScreenY;
            ptr->delta_x = DeltaX;
            ptr->delta_y = DeltaY;
            ptr->wheel_ticks_x = WheelTicksX;
            ptr->wheel_ticks_y = WheelTicksY;
            ptr->delta_units = DeltaUnits;
            ptr->phase = Phase;
            ptr->momentum_phase = MomentumPhase;
            ptr->rails_mode = RailsMode;
            ptr->acceleration_ratio_x = AccelerationRatioX;
            ptr->acceleration_ratio_y = AccelerationRatioY;
        }

        #endregion
    }
}
