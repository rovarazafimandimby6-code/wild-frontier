# Mobile controls setup (Unity)

This document describes the first touch-control layer. It does not create a Unity scene or UI prefab automatically; wire the components in the Unity Editor.

## Required scene objects
1. An EventSystem with the UI Input Module supported by the project's active input configuration.
2. A Canvas configured for the target landscape orientation and safe-area handling.
3. A left-side joystick background with a child handle.
4. A transparent right-side UI panel covering the camera-look region.
5. A sprint button.

## Component wiring
- Add `FloatingJoystick` to the joystick background. Assign its background and handle RectTransforms. Set Floating Origin to true if the joystick should appear where the player first touches.
- Add `MobileLookArea` to the transparent right-side panel. Ensure it can receive raycasts (for example, use an Image with low/zero alpha and Raycast Target enabled).
- Add `PlayerMobileInputAdapter` to a scene object. Assign the joystick, look area, player motor and camera rig.
- Add `SprintHoldButton` to the sprint button and assign the input adapter.
- Ensure the joystick and look panel do not overlap in their raycast regions.

## First-pass layout
- Left lower quadrant: movement joystick.
- Right half: camera drag area.
- Right lower corner: sprint button.
- Keep the interface sparse; combat/action buttons will be added after movement and camera feel are validated.

## Validation checklist
- Dragging the joystick moves relative to camera facing.
- Releasing the joystick immediately stops horizontal movement.
- Dragging the right side rotates the camera.
- Holding sprint increases movement speed; releasing or leaving the button resets sprint.
- UI remains usable in landscape on a narrow phone.
- Test on a physical Android device; editor mouse testing is not sufficient.

## Input-system note
The scripts use Unity's EventSystems pointer interfaces and do not depend on the newer Input System package. The project still needs a correctly configured EventSystem and UI input module.
