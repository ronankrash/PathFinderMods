using Kingmaker.UI.Common;
using UnityEngine;

namespace FreeCamera
{
    public static class ControllerInput
    {
        private static float r3HoldStartTime = -1f;
        private static bool r3WasDown;

        public static bool IsModifierHeld()
        {
            return Input.GetKey(Main.settings.ControllerModifierButton);
        }

        public static void ProcessControllerInput(object cameraRigInstance, ref Vector3 targetPosition, float rotationRatio, float rotationTime)
        {
            if (!Main.settings.ControllerEnabled)
                return;

            if (UIUtility.IsGlobalMap())
                return;

            bool r3Down = false;
            try { r3Down = Input.GetKey(Main.settings.ControllerModifierButton); }
            catch { return; }

            if (!r3Down)
            {
                if (r3WasDown && r3HoldStartTime > 0f)
                {
                    float holdDuration = Time.unscaledDeltaTime; // not useful on release frame
                    r3HoldStartTime = -1f;
                }
                r3WasDown = false;
                r3HoldStartTime = -1f;
                return;
            }

            // R3 just pressed — start tracking hold time
            if (!r3WasDown)
            {
                r3HoldStartTime = Time.unscaledDeltaTime; // accumulate from here
                r3WasDown = true;
                r3HoldStartTime = 0f;
            }
            else
            {
                r3HoldStartTime += Time.unscaledDeltaTime;
            }

            // Long-press reset: R3 held > threshold
            if (r3HoldStartTime >= Main.settings.ControllerResetHoldSeconds)
            {
                PerformCameraReset(cameraRigInstance, ref targetPosition);
                r3HoldStartTime = -999f; // prevent repeated resets until release
                return;
            }

            float dt = Time.unscaledDeltaTime;

            // --- Rotation (Y-axis) via right stick X ---
            float rotX = ReadAxis(Main.settings.ControllerRightStickXAxis);
            if (Mathf.Abs(rotX) > Main.settings.ControllerStickDeadzone)
            {
                ApplyYawRotation(cameraRigInstance, rotX, rotationRatio, rotationTime);
            }

            // --- Pitch (X-axis) via right stick Y ---
            float rotY = ReadAxis(Main.settings.ControllerRightStickYAxis);
            if (Mathf.Abs(rotY) > Main.settings.ControllerStickDeadzone)
            {
                ApplyPitchRotation(cameraRigInstance, rotY, rotationRatio, rotationTime);
            }

            // --- Zoom/FOV via triggers or LB/RB ---
            float zoomIn = ReadAxis(Main.settings.ControllerZoomInAxis);
            float zoomOut = ReadAxis(Main.settings.ControllerZoomOutAxis);
            bool lbHeld = ReadButton(Main.settings.ControllerZoomInButton);
            bool rbHeld = ReadButton(Main.settings.ControllerZoomOutButton);

            float zoomDelta = 0f;
            if (Mathf.Abs(zoomIn) > Main.settings.ControllerTriggerDeadzone)
                zoomDelta += zoomIn;
            if (Mathf.Abs(zoomOut) > Main.settings.ControllerTriggerDeadzone)
                zoomDelta -= zoomOut;
            if (lbHeld) zoomDelta += 1f;
            if (rbHeld) zoomDelta -= 1f;

            if (Mathf.Abs(zoomDelta) > 0.01f)
            {
                ApplyZoomChange(zoomDelta, dt);
            }

            // --- Elevation via D-pad Y or configurable buttons ---
            float dpadY = ReadAxis(Main.settings.ControllerDpadYAxis);
            bool elevUpBtn = ReadButton(Main.settings.ControllerElevateUpButton);
            bool elevDownBtn = ReadButton(Main.settings.ControllerElevateDownButton);

            float elevDelta = 0f;
            if (Mathf.Abs(dpadY) > 0.5f)
                elevDelta = dpadY > 0 ? 1f : -1f;
            if (elevUpBtn) elevDelta = 1f;
            if (elevDownBtn) elevDelta = -1f;

            if (Mathf.Abs(elevDelta) > 0.01f)
            {
                ApplyElevationChange(ref targetPosition, elevDelta, dt);
            }

            // --- Debug logging ---
            if (Main.settings.ControllerDebugLog)
            {
                LogDebugAxes();
            }
        }

        private static void ApplyYawRotation(object cameraRigInstance, float stickValue, float rotationRatio, float rotationTime)
        {
            var rig = cameraRigInstance as Component;
            if (rig == null) return;

            Vector3 eulerAngles = rig.transform.rotation.eulerAngles;
            eulerAngles.y += stickValue * Main.settings.ControllerRotationSpeed * Time.unscaledDeltaTime * 60f;

            rig.transform.eulerAngles = eulerAngles;
        }

        private static void ApplyPitchRotation(object cameraRigInstance, float stickValue, float rotationRatio, float rotationTime)
        {
            var rig = cameraRigInstance as Component;
            if (rig == null) return;

            Vector3 eulerAngles = rig.transform.rotation.eulerAngles;
            eulerAngles.x += -stickValue * Main.settings.ControllerPitchSpeed * Time.unscaledDeltaTime * 60f;

            rig.transform.eulerAngles = eulerAngles;
        }

        private static void ApplyZoomChange(float zoomDelta, float dt)
        {
            // TODO: Integrate with CameraZoom.TickZoom's scroll position for smooth FOV changes.
            // For now, store a pending zoom delta that the TickZoom patch can consume.
            pendingControllerZoom += zoomDelta * Main.settings.ControllerZoomSpeed * dt;
        }

        public static float pendingControllerZoom = 0f;

        private static void ApplyElevationChange(ref Vector3 targetPosition, float direction, float dt)
        {
            float e = direction * Main.settings.ControllerElevationSpeed * dt;
            targetPosition = targetPosition + new Vector3(0, e, 0);
            if (targetPosition.y <= 0)
                targetPosition = new Vector3(targetPosition.x, 0.01f, targetPosition.z);
            Main.elevated += e;
        }

        private static void PerformCameraReset(object cameraRigInstance, ref Vector3 targetPosition)
        {
            var rig = cameraRigInstance as Component;
            if (rig == null) return;

            rig.transform.eulerAngles = new Vector3(0, rig.transform.rotation.eulerAngles.y, 0);
            Main.elevated = 0;

            if (Main.settings.ControllerDebugLog)
                Main.Dbgl("Controller: Camera reset via long-press R3");
        }

        private static float ReadAxis(string axisName)
        {
            if (string.IsNullOrEmpty(axisName))
                return 0f;
            try
            {
                return Input.GetAxis(axisName);
            }
            catch
            {
                return 0f;
            }
        }

        private static bool ReadButton(string buttonName)
        {
            if (string.IsNullOrEmpty(buttonName))
                return false;
            try
            {
                return Input.GetKey(buttonName);
            }
            catch
            {
                return false;
            }
        }

        private static float debugLogCooldown = 0f;
        private static void LogDebugAxes()
        {
            debugLogCooldown -= Time.unscaledDeltaTime;
            if (debugLogCooldown > 0f) return;
            debugLogCooldown = 1f; // Log once per second max

            string msg = "FreeCamera Controller Debug:\n";
            msg += $"  RStickX ({Main.settings.ControllerRightStickXAxis}): {ReadAxis(Main.settings.ControllerRightStickXAxis):F3}\n";
            msg += $"  RStickY ({Main.settings.ControllerRightStickYAxis}): {ReadAxis(Main.settings.ControllerRightStickYAxis):F3}\n";
            msg += $"  ZoomIn ({Main.settings.ControllerZoomInAxis}): {ReadAxis(Main.settings.ControllerZoomInAxis):F3}\n";
            msg += $"  ZoomOut ({Main.settings.ControllerZoomOutAxis}): {ReadAxis(Main.settings.ControllerZoomOutAxis):F3}\n";
            msg += $"  DpadY ({Main.settings.ControllerDpadYAxis}): {ReadAxis(Main.settings.ControllerDpadYAxis):F3}\n";
            msg += $"  Modifier ({Main.settings.ControllerModifierButton}): held\n";
            msg += $"  R3 hold time: {r3HoldStartTime:F2}s";
            Main.Dbgl(msg);
        }
    }
}
