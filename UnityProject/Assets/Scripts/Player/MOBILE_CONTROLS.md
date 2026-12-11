# Mobile touch controls setup

The touch input scripts are source code only; the Unity Canvas must be assembled in the Editor.

## Required scene objects

1. Add an EventSystem to the scene. Use the Input System UI Input Module or Standalone Input Module matching the project's active input handling setting.
2. Add a Screen Space - Overlay Canvas with a Canvas Scaler set to Scale With Screen Size.
3. Create a transparent UI Image on the lower-left side. Enable Raycast Target and add MobileTouchSurface. Set Mode to MoveJoystick.
4. Create a transparent UI Image covering the right half of the screen. Enable Raycast Target and add MobileTouchSurface. Set Mode to LookDrag.
5. Ensure both images are under the Canvas and do not overlap in a way that blocks each other's pointer events.
6. Add visible joystick artwork later as child UI images; keep the raycast surface on the parent.
7. Test with multi-touch on an Android device. The movement and look surfaces must be usable simultaneously.

## Current behavior

- Left surface: virtual joystick movement, clamped to a unit circle.
- Right surface: drag to rotate the camera.
- Keyboard and mouse remain available for Editor testing.
- The first prototype does not yet include jump, sprint, crouch, firing, or remappable controls.

## Important compatibility note

PlayerMotor currently uses Unity's legacy Input Manager axes for keyboard/mouse fallback. Set Active Input Handling to Input Manager (Old) or Both in Project Settings unless the fallback is migrated to the new Input System.
