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
            if (movementJoystick != null)
            {
                playerMotor?.SetMoveInput(movementJoystick.Value);
                playerMotor?.SetSprint(sprintHeld ||
                    (sprintWhileJoystickHeld && movementJoystick.IsPressed));
            }

            if (lookArea != null && cameraRig != null)
                cameraRig.SetLookInput(lookArea.ConsumeLookDelta());
        }

        private void OnDisable()
        {
            playerMotor?.SetMoveInput(Vector2.zero);
            playerMotor?.SetSprint(false);
            sprintHeld = false;
        }
    }
}
