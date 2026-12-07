using UnityEngine;
using WildFrontier.CameraSystem;
using WildFrontier.InputSystem;
using WildFrontier.Player;

namespace WildFrontier.InputSystem
{
    public sealed class PlayerMobileInputAdapter : MonoBehaviour
    {
        [SerializeField] private FloatingJoystick movementJoystick;
        [SerializeField] private MobileLookArea lookArea;
        [SerializeField] private ThirdPersonPlayerMotor playerMotor;
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private bool sprintWhileJoystickHeld = false;

        private bool sprintHeld;

        public void SetSprintHeld(bool held) => sprintHeld = held;

        private void Update()
        {
            if (playerMotor != null)
            {
                Vector2 movement = movementJoystick != null
                    ? movementJoystick.Value
                    : Vector2.zero;
                bool sprint = movementJoystick != null &&
                    (sprintHeld || (sprintWhileJoystickHeld && movementJoystick.IsPressed));
                playerMotor.SetMoveInput(movement);
                playerMotor.SetSprint(sprint);
                WildFrontier.World.RideableTransportController.CurrentMountedVehicle?.SetDriveInput(movement);
            }

            if (lookArea != null && cameraRig != null)
                cameraRig.SetLookInput(lookArea.ConsumeLookDelta());
        }

        private void OnDisable()
        {
            playerMotor?.SetMoveInput(Vector2.zero);
            playerMotor?.SetSprint(false);
            WildFrontier.World.RideableTransportController.CurrentMountedVehicle?.SetDriveInput(Vector2.zero);
            sprintHeld = false;
            cameraRig?.SetLookInput(Vector2.zero);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) OnDisable();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) OnDisable();
        }
    }
}
