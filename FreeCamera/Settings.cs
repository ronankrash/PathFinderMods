using UnityModManagerNet;

namespace FreeCamera
{
    public class Settings : UnityModManager.ModSettings
    {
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
        public float FOVMax { get; set; } = 90;
        public float FOVMin { get; set; } = 1;

        // --- Controller settings ---
        public bool ControllerEnabled { get; set; } = true;
        public string ControllerModifierButton { get; set; } = "joystick button 9";
        public string ControllerRightStickXAxis { get; set; } = "Joy1 Axis 4";
        public string ControllerRightStickYAxis { get; set; } = "Joy1 Axis 5";
        public string ControllerZoomInAxis { get; set; } = "Joy1 Axis 9";
        public string ControllerZoomOutAxis { get; set; } = "Joy1 Axis 10";
        public string ControllerZoomInButton { get; set; } = "joystick button 5";
        public string ControllerZoomOutButton { get; set; } = "joystick button 4";
        public string ControllerDpadYAxis { get; set; } = "Joy1 Axis 7";
        public string ControllerElevateUpButton { get; set; } = "";
        public string ControllerElevateDownButton { get; set; } = "";
        public float ControllerStickDeadzone { get; set; } = 0.15f;
        public float ControllerTriggerDeadzone { get; set; } = 0.1f;
        public float ControllerRotationSpeed { get; set; } = 2.0f;
        public float ControllerPitchSpeed { get; set; } = 1.5f;
        public float ControllerZoomSpeed { get; set; } = 3.0f;
        public float ControllerElevationSpeed { get; set; } = 2.0f;
        public float ControllerResetHoldSeconds { get; set; } = 1.0f;
        public bool ControllerDebugLog { get; set; } = false;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}