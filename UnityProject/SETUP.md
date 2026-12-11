# Unity prototype setup

This repository currently holds source scripts and project documentation. It is not yet a complete Unity project and cannot produce an APK as-is.

## Create the editor project

1. Install a Unity LTS release with Android Build Support, Android SDK & NDK Tools, and OpenJDK modules.
2. In Unity Hub, create a 3D Core project in the repository's `UnityProject` folder.
3. Keep the existing `Assets/Scripts` directory when Unity creates the project.
4. Use the built-in Input Manager for this first desktop-testable script pass. A later milestone will replace/extend input with on-screen Android controls.
5. Create a test scene and add a floor with a collider.
6. Create a Player object with a CharacterController and PlayerHealth; add PlayerMotor and assign the camera pivot.
7. Create an Infected object with a NavMeshAgent and InfectedChaser. Bake a NavMesh for the floor and ensure the agent can navigate it.
8. Create a pickup object with a trigger collider and HealthPickup.
9. Test movement, chase behavior, health changes, and pickup collection in the Editor before attempting Android packaging.

## Android packaging

1. Switch the Unity build target to Android.
2. Set a unique application identifier and supported minimum Android API level.
3. Configure orientation and quality settings for landscape mobile play.
4. Build a development APK and install it on a physical Android device.
5. Record device model, Android version, frame rate, memory use, and any runtime errors.

## Known limitations

- No Unity scene, prefabs, materials, audio, or art assets are committed yet.
- PlayerMotor currently uses legacy Input Manager axes; on-screen touch controls are not implemented.
- InfectedChaser requires a baked NavMesh.
- C/C++ plugins are intentionally not included until a measured performance need exists.
- No APK has been built or tested.
