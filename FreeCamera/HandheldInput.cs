using Kingmaker;
using UnityEngine;

namespace FreeCamera
{
    /// <summary>
    /// Gamepad-friendly input for handheld devices (e.g. ASUS ROG Ally).
    /// Keyboard bindings still work; when HandheldMode is on, parallel gamepad bindings are checked too.
    /// </summary>
    internal static class HandheldInput
    {
        public static bool UseGamepad(Settings settings) => settings.HandheldMode;

        public static bool QuickZoomModHeld(Settings settings) =>
            AedenthornUtils.CheckInputHeld(settings.QuickZoomModKey, settings.GamepadQuickZoomModButton, UseGamepad(settings));

        public static bool ElevationModHeld(Settings settings) =>
            AedenthornUtils.CheckInputHeld(settings.ElevationModKey, settings.GamepadElevationModButton, UseGamepad(settings));

        public static bool XRotateModHeld(Settings settings) =>
            AedenthornUtils.CheckInputHeld(settings.XRotateModKey, settings.GamepadXRotateModButton, UseGamepad(settings));

        public static bool ZRotateModHeld(Settings settings) =>
            AedenthornUtils.CheckInputHeld(settings.ZRotateModKey, settings.GamepadZRotateModButton, UseGamepad(settings));

        public static bool ResetModHeld(Settings settings) =>
            AedenthornUtils.CheckInputHeld(settings.ResetModKey, settings.GamepadResetModButton, UseGamepad(settings));

        public static bool ResetPressed(Settings settings) =>
            AedenthornUtils.CheckInputDown(settings.ResetKey, settings.GamepadResetButton, UseGamepad(settings));

        public static bool AllowsZoomInput(Settings settings)
        {
            if (!UseGamepad(settings))
                return Game.Instance.IsControllerMouse;

            return Game.Instance.IsControllerMouse || Game.Instance.IsControllerGamepad;
        }

        public static float GetZoomDelta(Settings settings)
        {
            var scroll = AedenthornUtils.GetAxis("Mouse ScrollWheel", settings.GamepadAxisDeadzone);
            if (scroll != 0f)
                return scroll;

            if (!UseGamepad(settings) || !Game.Instance.IsControllerGamepad)
                return 0f;

            return AedenthornUtils.GetAxis(settings.GamepadZoomAxis, settings.GamepadAxisDeadzone);
        }

        public static float GetElevationDirection(Settings settings)
        {
            if (AedenthornUtils.CheckKeyHeld(settings.ElevateUpKey, false))
                return 1f;
            if (AedenthornUtils.CheckKeyHeld(settings.ElevateDownKey, false))
                return -1f;

            if (!UseGamepad(settings) || !ElevationModHeld(settings))
                return 0f;

            return Mathf.Sign(AedenthornUtils.GetAxis(settings.GamepadElevationAxis, settings.GamepadAxisDeadzone));
        }

        /// <summary>Positive = rotate one way, negative = the other. Zero if inactive.</summary>
        public static float GetXRotationDirection(Settings settings)
        {
            if (AedenthornUtils.CheckKeyHeld(settings.RotateLeftKey, false))
                return 1f;
            if (AedenthornUtils.CheckKeyHeld(settings.RotateRightKey, false))
                return -1f;

            if (!UseGamepad(settings) || !XRotateModHeld(settings))
                return 0f;

            return -AedenthornUtils.GetAxis(settings.GamepadXRotateAxis, settings.GamepadAxisDeadzone);
        }

        public static float GetZRotationDirection(Settings settings)
        {
            if (AedenthornUtils.CheckKeyHeld(settings.RotateLeftKey, false))
                return -1f;
            if (AedenthornUtils.CheckKeyHeld(settings.RotateRightKey, false))
                return 1f;

            if (!UseGamepad(settings) || !ZRotateModHeld(settings))
                return 0f;

            return -AedenthornUtils.GetAxis(settings.GamepadZRotateAxis, settings.GamepadAxisDeadzone);
        }

        public static bool WantsFreeLookRotation(Settings settings) =>
            XRotateModHeld(settings) || ZRotateModHeld(settings);

        public static Vector2 GetFreeLookStickDelta(Settings settings)
        {
            if (!UseGamepad(settings) || !WantsFreeLookRotation(settings))
                return Vector2.zero;

            var x = AedenthornUtils.GetAxis(settings.GamepadFreeLookAxisX, settings.GamepadAxisDeadzone);
            var y = AedenthornUtils.GetAxis(settings.GamepadFreeLookAxisY, settings.GamepadAxisDeadzone);
            if (x == 0f && y == 0f)
                return Vector2.zero;

            return new Vector2(x, y);
        }
    }
}
