using UnityModManagerNet;

namespace FreeCamera
{
    public class Settings : UnityModManager.ModSettings
    {
        /// <summary>Enable parallel gamepad bindings for handheld play (ROG Ally, etc.).</summary>
        public bool HandheldMode { get; set; } = true;

        public string ResetModKey { get; set; } = "left shift";
        public string ResetKey { get; set; } = "r";
        public string QuickZoomModKey { get; set; } = "left shift";
        public float QuickZoomSpeed { get; set; } = 5;
        public float MouseRotationSpeed { get; set; } = 1;
        public string ElevationModKey { get; set; } = "left ctrl";
        public string ElevateUpKey { get; set; } = "w";
        public string ElevateDownKey { get; set; } = "s";
        public string XRotateModKey { get; set; } = "left shift";
        public string ZRotateModKey { get; set; } = "left ctrl";
        public string RotateLeftKey { get; set; } = "q";
        public string RotateRightKey { get; set; } = "e";
        public float FOVMax { get; set; } = 85;
        public float FOVMin { get; set; } = 15;

        // Xbox-style gamepad defaults (ROG Ally built-in controller)
        public float GamepadAxisDeadzone { get; set; } = 0.2f;
        public string GamepadZoomAxis { get; set; } = "Joystick Axis 6";
        public string GamepadQuickZoomModButton { get; set; } = "joystick button 4";
        public string GamepadElevationModButton { get; set; } = "joystick button 5";
        public string GamepadElevationAxis { get; set; } = "Joystick Axis 6";
        public string GamepadXRotateModButton { get; set; } = "joystick button 4";
        public string GamepadZRotateModButton { get; set; } = "joystick button 5";
        public string GamepadXRotateAxis { get; set; } = "Joystick Axis 2";
        public string GamepadZRotateAxis { get; set; } = "Joystick Axis 1";
        public string GamepadFreeLookAxisX { get; set; } = "Joystick Axis 4";
        public string GamepadFreeLookAxisY { get; set; } = "Joystick Axis 5";
        public string GamepadResetModButton { get; set; } = "joystick button 4";
        public string GamepadResetButton { get; set; } = "joystick button 3";
        public float GamepadStickRotationSpeed { get; set; } = 3f;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}
