using System;
using System.Runtime.InteropServices;
using NUnit.Framework;
using Xilium.CefGlue;

namespace CefGlue.Tests
{
    /// <summary>
    /// Guards the layout of the hand-written interop structs for the CEF 158 unified input
    /// API. Those structs mirror C declarations in
    /// <c>cef/include/internal/cef_types_input.h</c>, and nothing else checks them: the
    /// runtime API-hash check compares version hashes, not struct layout, so a wrong field
    /// order — or a member a later CEF appends — stays invisible until a callback fires and
    /// reads garbage. The expected sizes come from <c>sizeof</c> on the CEF 158.0.7 headers
    /// compiled for 64-bit, which is the only word size this fork ships. Deliberately does
    /// not inherit <c>TestBase</c>, so no browser starts. Reflection is used because the
    /// interop types are internal to Xilium.CefGlue.
    /// </summary>
    public class InputEventLayoutTests
    {
        [TestCase("cef_keyboard_input_event_t", 56)]
        [TestCase("cef_input_event_context_t", 24)]
        [TestCase("cef_mouse_input_event_t", 112)]
        [TestCase("cef_gesture_input_event_t", 136)]
        [TestCase("cef_wheel_input_event_t", 80)]
        // Control: a struct that predates this API, so a broken expectation shows up as a
        // failure in the test itself rather than looking like a defect in the new structs.
        [TestCase("cef_key_event_t", 40)]
        public void InteropStruct_MatchesTheNativeSize(string name, int expectedSize)
        {
            var type = typeof(CefBrowser).Assembly.GetType("Xilium.CefGlue.Interop." + name);

            Assert.That(type, Is.Not.Null, $"{name} is missing from the interop layer.");
            Assert.That(Marshal.SizeOf(type), Is.EqualTo(expectedSize),
                $"{name} does not match the C declaration in cef_types_input.h.");
        }

        // CefDomCode and CefDomKey are transcribed from the Chromium tables that
        // cef_types_keyboard_codes.h includes, and those tables live under include/base/,
        // which this repository does not track - so a regeneration cannot be diffed against
        // the headers. Spot-check the encodings an upgrade would break: USB page/id for a
        // code, and the Unicode/named flag for a key.
        [TestCase(CefDomCode.None, 0x000000u)]
        [TestCase(CefDomCode.UsA, 0x070004u)]
        [TestCase(CefDomCode.ShiftLeft, 0x0700E1u)]
        public void DomCode_MatchesTheNativeEncoding(CefDomCode code, uint expected)
        {
            Assert.That((uint)code, Is.EqualTo(expected));
        }

        [TestCase(CefDomKey.None, 0x000000u)]
        [TestCase(CefDomKey.UnicodeFlag, 0x400000u)]
        [TestCase(CefDomKey.DeadFlag, 0x600000u)]
        // Enter is encoded as a Unicode key (carriage return), F1 as a named key.
        [TestCase(CefDomKey.Enter, 0x40000Du)]
        [TestCase(CefDomKey.F1, 0x200801u)]
        public void DomKey_MatchesTheNativeEncoding(CefDomKey key, uint expected)
        {
            Assert.That((uint)key, Is.EqualTo(expected));
        }
    }
}
