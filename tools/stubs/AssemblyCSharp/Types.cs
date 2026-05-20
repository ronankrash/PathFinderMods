using UnityEngine;

namespace Kingmaker
{
    public class Game
    {
        public static Game Instance { get; }
        public bool IsControllerMouse { get; }
        public bool IsControllerGamepad { get; }
    }
}

namespace Kingmaker.Settings
{
    public static class SettingsRoot
    {
        public static ControlsSettings Controls { get; }

        public class ControlsSettings
        {
            public float CameraRotationSpeedKeyboard { get; }
        }
    }
}

namespace Kingmaker.UI.Common
{
    public static class UIUtility
    {
        public static bool IsGlobalMap() { return false; }
    }
}

namespace Kingmaker.View
{
    public class CameraZoom : MonoBehaviour
    {
        public bool IsScrollBusy { get; }
        public bool IsOutOfScreen { get; }
        public float CurrentNormalizePosition { get; }
        public float FovMax { get; }
        public float FovMin { get; }
        public void TickZoom() { }
    }

    public class CameraRig : MonoBehaviour
    {
        public static float ConsoleRotationMod;
        public void TickRotate() { }
    }
}
