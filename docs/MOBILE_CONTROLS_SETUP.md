# Android mobile controls setup

This adds a touch joystick and a hold-to-sprint button to the existing third-person controller.

## Scripts
- `VirtualJoystick.cs`: drag joystick background; handle follows the finger.
- `SprintHoldButton.cs`: sprint is active while the button is held.
- `ThirdPersonController.cs`: reads the joystick when assigned; otherwise keeps keyboard fallback for editor testing.

## Unity UI setup
1. Create a Canvas (Screen Space - Overlay) and ensure the scene has an EventSystem.
2. Add a UI Image near the bottom-left as the joystick background. Add a smaller UI Image as its child handle.
3. Add `VirtualJoystick` to the background and assign its Background and Handle fields.
4. Add a UI Button (or Image with a raycast target) near the bottom-right for sprint. Add `SprintHoldButton` and assign the player object.
5. On the player object, assign the joystick to `Mobile Joystick` in `ThirdPersonController`.
6. For reliable touch UI, use a Canvas Scaler set to Scale With Screen Size and test multiple screen aspect ratios.

## Notes
- The joystick uses Unity's EventSystem pointer interfaces and supports touch input.
- Keep the sprint button reachable without covering the camera view.
- This is source code and setup guidance, not a built Unity project or APK. Test on a real Android device before release.
