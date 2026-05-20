using Xunit;

namespace FreeCamera.Tests
{
    public class SettingsTests
    {
        [Fact]
        public void DefaultSettings_ControllerEnabled()
        {
            var settings = new TestableSettings();
            Assert.True(settings.ControllerEnabled);
        }

        [Fact]
        public void DefaultSettings_ModifierButton_IsR3()
        {
            var settings = new TestableSettings();
            Assert.Equal("joystick button 9", settings.ControllerModifierButton);
        }

        [Fact]
        public void DefaultSettings_Deadzones_AreReasonable()
        {
            var settings = new TestableSettings();
            Assert.True(settings.ControllerStickDeadzone >= 0.05f);
            Assert.True(settings.ControllerStickDeadzone <= 0.5f);
            Assert.True(settings.ControllerTriggerDeadzone >= 0.05f);
            Assert.True(settings.ControllerTriggerDeadzone <= 0.5f);
        }

        [Fact]
        public void DefaultSettings_Speeds_ArePositive()
        {
            var settings = new TestableSettings();
            Assert.True(settings.ControllerRotationSpeed > 0f);
            Assert.True(settings.ControllerPitchSpeed > 0f);
            Assert.True(settings.ControllerZoomSpeed > 0f);
            Assert.True(settings.ControllerElevationSpeed > 0f);
        }

        [Fact]
        public void DefaultSettings_ResetHoldTime_IsReasonable()
        {
            var settings = new TestableSettings();
            Assert.True(settings.ControllerResetHoldSeconds >= 0.3f);
            Assert.True(settings.ControllerResetHoldSeconds <= 5f);
        }

        [Fact]
        public void DefaultSettings_AxisNames_AreNotEmpty()
        {
            var settings = new TestableSettings();
            Assert.False(string.IsNullOrEmpty(settings.ControllerRightStickXAxis));
            Assert.False(string.IsNullOrEmpty(settings.ControllerRightStickYAxis));
        }

        [Fact]
        public void DefaultSettings_DebugLog_IsDisabledByDefault()
        {
            var settings = new TestableSettings();
            Assert.False(settings.ControllerDebugLog);
        }

        [Fact]
        public void DefaultSettings_FOVRange_IsValid()
        {
            var settings = new TestableSettings();
            Assert.True(settings.FOVMax > settings.FOVMin);
        }

        [Fact]
        public void DefaultSettings_KeyboardSettings_Preserved()
        {
            var settings = new TestableSettings();
            Assert.Equal("left shift", settings.ResetModKey);
            Assert.Equal("r", settings.ResetKey);
            Assert.Equal("left ctrl", settings.ElevationModKey);
            Assert.Equal("w", settings.ElevateUpKey);
            Assert.Equal("s", settings.ElevateDownKey);
            Assert.Equal("q", settings.RotateLeftKey);
            Assert.Equal("e", settings.RotateRightKey);
        }

        [Fact]
        public void DefaultSettings_ZoomButtons_AreLBRB()
        {
            var settings = new TestableSettings();
            Assert.Equal("joystick button 5", settings.ControllerZoomInButton);
            Assert.Equal("joystick button 4", settings.ControllerZoomOutButton);
        }
    }

    /// <summary>
    /// Mirrors FreeCamera.Settings defaults without UMM dependency.
    /// Must be kept in sync with FreeCamera/Settings.cs.
    /// </summary>
    public class TestableSettings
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
    }
}
