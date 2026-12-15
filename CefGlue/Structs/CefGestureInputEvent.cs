namespace Xilium.CefGlue
{
    using System;
    using Xilium.CefGlue.Interop;

    /// <summary>
    /// Portable gesture snapshot. <see cref="EventType"/> determines which
    /// subtype-specific members apply; leave the others at zero. Positions are
    /// floating point DIPs: when sending, relative to the browser view; in callbacks,
    /// relative to the receiving widget after input routing.
    /// </summary>
    public unsafe sealed class CefGestureInputEvent
    {
        /// <summary>
        /// Gesture event type. Determines which subtype-specific members apply.
        /// </summary>
        public CefGestureInputEventType EventType { get; set; }

        /// <summary>
        /// Combination of modifier flags for keyboard modifiers, lock state, held
        /// mouse buttons, and event-source attributes. Precision-scrolling and
        /// scroll-by-page flags are not valid for gesture input; specify scrolling
        /// units with <see cref="DeltaUnits"/>.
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
        /// Device or scrolling source that generated the gesture. Sending requires an
        /// initialized source, such as <see cref="CefGestureDevice.Touchpad"/> or
        /// <see cref="CefGestureDevice.Touchscreen"/>.
        /// </summary>
        public CefGestureDevice SourceDevice { get; set; }

        /// <summary>
        /// Device classification of the first touch point in the gesture sequence. Use
        /// <see cref="CefPointerType.Unknown"/> when the initiating pointer type is
        /// unavailable, which is the default.
        /// </summary>
        public CefPointerType PrimaryPointerType { get; set; } = CefPointerType.Unknown;

        /// <summary>
        /// Correlation ID of the first touch event in the gesture sequence. Use zero
        /// when there is no associated touch event.
        /// </summary>
        public uint PrimaryUniqueTouchEventId { get; set; }

        /// <summary>
        /// For touchscreen gestures, correlation ID of the touch event that released
        /// this gesture from Chromium's touch-disposition filter. Zero is used when the
        /// gesture was not released through a touch event, including synthesized
        /// gestures, pinches, and gestures from other source devices.
        /// </summary>
        public uint UniqueTouchEventId { get; set; }

        /// <summary>
        /// True if the source touch event was marked to block subsequent input.
        /// Describes source touch dispatch policy independently of whether the gesture
        /// is consumed.
        /// </summary>
        public bool IsSourceTouchEventSetBlocking { get; set; }

        /// <summary>
        /// Tap count for Tap, TapUnconfirmed and DoubleTap, or tap-down count for
        /// TapDown. Must be nonnegative. Set to zero for other event types.
        /// </summary>
        public int TapCount { get; set; }

        /// <summary>
        /// Nonnegative horizontal extent of the contact area in DIPs, for the tap-like
        /// event types. For TwoFingerTap it describes the first finger's contact area.
        /// Set to zero for other event types.
        /// </summary>
        public float Width { get; set; }

        /// <summary>
        /// Nonnegative vertical extent of the contact area in DIPs. The event types and
        /// contact selection are the same as for <see cref="Width"/>.
        /// </summary>
        public float Height { get; set; }

        /// <summary>
        /// Horizontal scroll amount in <see cref="DeltaUnits"/>: for ScrollBegin the
        /// initial movement hint, for ScrollUpdate the scroll delta, and for ScrollEnd
        /// the latency-compensated delta not already sent as updates. Positive values
        /// scroll left. Set to zero for other event types.
        /// </summary>
        public float DeltaX { get; set; }

        /// <summary>
        /// Vertical scroll amount in <see cref="DeltaUnits"/>, with the same subtype
        /// meanings as <see cref="DeltaX"/>. Positive values scroll up. Set to zero for
        /// other event types.
        /// </summary>
        public float DeltaY { get; set; }

        /// <summary>
        /// Horizontal ScrollUpdate delta before axis locking or snapping, with the same
        /// sign convention as <see cref="DeltaX"/>. Set to zero for other event types.
        /// </summary>
        public float DeltaXUnconstrained { get; set; }

        /// <summary>
        /// Vertical ScrollUpdate delta before axis locking or snapping, with the same
        /// sign convention as <see cref="DeltaY"/>. Set to zero for other event types.
        /// </summary>
        public float DeltaYUnconstrained { get; set; }

        /// <summary>
        /// Granularity of scroll hints or deltas for the scroll event types, including
        /// unconstrained update deltas. Set to zero for other event types.
        /// </summary>
        public CefGestureScrollUnits DeltaUnits { get; set; }

        /// <summary>
        /// Momentum phase for the scroll event types: 0 unknown, 1 non-momentum,
        /// 2 momentum. Touchscreen scrolling uses zero and represents flinging with
        /// FlingStart. Set to zero for other event types.
        /// </summary>
        public int InertialPhase { get; set; }

        /// <summary>
        /// Number of pointers down at ScrollBegin. Must be nonnegative. Set to zero for
        /// other event types.
        /// </summary>
        public int PointerCount { get; set; }

        /// <summary>
        /// Relative scale factor for PinchUpdate. Must be positive: 1 leaves the scale
        /// unchanged, values greater than 1 zoom in, and values less than 1 zoom out.
        /// Set to zero for other event types.
        /// </summary>
        public float Scale { get; set; }

        /// <summary>
        /// Initial horizontal fling velocity in pixels per second for FlingStart. Set
        /// to zero for other event types.
        /// </summary>
        public float VelocityX { get; set; }

        /// <summary>
        /// Initial vertical fling velocity in pixels per second for FlingStart. Set to
        /// zero for other event types.
        /// </summary>
        public float VelocityY { get; set; }

        /// <summary>
        /// True to target the viewport instead of using normal gesture targeting.
        /// Applies to ScrollBegin, FlingStart and FlingCancel, where viewport targeting
        /// skips the normal hit test. Set to false for other event types.
        /// </summary>
        public bool TargetViewport { get; set; }

        /// <summary>
        /// For FlingCancel, true to exclude this cancellation from fling boosting, which
        /// combines successive flings into a continuation. Set to false for other event
        /// types.
        /// </summary>
        public bool PreventBoosting { get; set; }

        /// <summary>
        /// For touchpad PinchBegin, PinchUpdate, PinchEnd and DoubleTap, true to offer
        /// the gesture as a wheel event first instead of dispatching it directly.
        /// Chromium may clear this flag and resubmit the gesture after the wheel
        /// acknowledgment. Set to false for other devices and event types.
        /// </summary>
        public bool NeedsWheelEvent { get; set; }

        /// <summary>
        /// For touchpad PinchUpdate, true to prevent page-scale changes while preserving
        /// wheel handling requested by <see cref="NeedsWheelEvent"/>. Set to false for
        /// other devices and event types.
        /// </summary>
        public bool ZoomDisabled { get; set; }

        /// <summary>
        /// For ScrollBegin, true when generated from a mouse wheel or scrollbar. For
        /// ScrollEnd, true when generated from a wheel event with a synthetic phase.
        /// False otherwise.
        /// </summary>
        public bool Synthetic { get; set; }

        /// <summary>
        /// For ScrollBegin, true to use the entire scroll sequence for cursor control
        /// instead of scrolling. Set to false for other event types.
        /// </summary>
        public bool CursorControl { get; set; }

        #region Interop

        internal static CefGestureInputEvent FromNative(cef_gesture_input_event_t* ptr)
        {
            if (ptr == null) throw new ArgumentNullException("ptr");

            return new CefGestureInputEvent
            {
                EventType = ptr->type,
                Modifiers = ptr->modifiers,
                Timestamp = ptr->timestamp,
                X = ptr->x,
                Y = ptr->y,
                ScreenX = ptr->screen_x,
                ScreenY = ptr->screen_y,
                SourceDevice = ptr->source_device,
                PrimaryPointerType = ptr->primary_pointer_type,
                PrimaryUniqueTouchEventId = ptr->primary_unique_touch_event_id,
                UniqueTouchEventId = ptr->unique_touch_event_id,
                IsSourceTouchEventSetBlocking = ptr->is_source_touch_event_set_blocking != 0,
                TapCount = ptr->tap_count,
                Width = ptr->width,
                Height = ptr->height,
                DeltaX = ptr->delta_x,
                DeltaY = ptr->delta_y,
                DeltaXUnconstrained = ptr->delta_x_unconstrained,
                DeltaYUnconstrained = ptr->delta_y_unconstrained,
                DeltaUnits = ptr->delta_units,
                InertialPhase = ptr->inertial_phase,
                PointerCount = ptr->pointer_count,
                Scale = ptr->scale,
                VelocityX = ptr->velocity_x,
                VelocityY = ptr->velocity_y,
                TargetViewport = ptr->target_viewport != 0,
                PreventBoosting = ptr->prevent_boosting != 0,
                NeedsWheelEvent = ptr->needs_wheel_event != 0,
                ZoomDisabled = ptr->zoom_disabled != 0,
                Synthetic = ptr->synthetic != 0,
                CursorControl = ptr->cursor_control != 0,
            };
        }

        internal void ToNative(cef_gesture_input_event_t* ptr)
        {
            if (ptr == null) throw new ArgumentNullException("ptr");

            ptr->size = (UIntPtr)cef_gesture_input_event_t.Size;
            ptr->type = EventType;
            ptr->modifiers = Modifiers;
            ptr->timestamp = Timestamp;
            ptr->x = X;
            ptr->y = Y;
            ptr->screen_x = ScreenX;
            ptr->screen_y = ScreenY;
            ptr->source_device = SourceDevice;
            ptr->primary_pointer_type = PrimaryPointerType;
            ptr->primary_unique_touch_event_id = PrimaryUniqueTouchEventId;
            ptr->unique_touch_event_id = UniqueTouchEventId;
            ptr->is_source_touch_event_set_blocking = IsSourceTouchEventSetBlocking ? 1 : 0;
            ptr->tap_count = TapCount;
            ptr->width = Width;
            ptr->height = Height;
            ptr->delta_x = DeltaX;
            ptr->delta_y = DeltaY;
            ptr->delta_x_unconstrained = DeltaXUnconstrained;
            ptr->delta_y_unconstrained = DeltaYUnconstrained;
            ptr->delta_units = DeltaUnits;
            ptr->inertial_phase = InertialPhase;
            ptr->pointer_count = PointerCount;
            ptr->scale = Scale;
            ptr->velocity_x = VelocityX;
            ptr->velocity_y = VelocityY;
            ptr->target_viewport = TargetViewport ? 1 : 0;
            ptr->prevent_boosting = PreventBoosting ? 1 : 0;
            ptr->needs_wheel_event = NeedsWheelEvent ? 1 : 0;
            ptr->zoom_disabled = ZoomDisabled ? 1 : 0;
            ptr->synthetic = Synthetic ? 1 : 0;
            ptr->cursor_control = CursorControl ? 1 : 0;
        }

        #endregion
    }
}
