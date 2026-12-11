# Unity project setup and Android prototype build

## Current repository contents

The repository currently contains Unity Assets source and an Editor scene builder. The Editor builder is designed to generate the actual scenes and prefab from inside Unity; it does not run in GitHub's source-check workflow.

## Prepare the Unity project

1. Install Unity Hub and a Unity Editor version 2022.2 or newer.
2. Add Android Build Support, Android SDK & NDK Tools, and OpenJDK modules to that Editor installation.
3. Create or open a Unity 3D project.
4. Copy/merge the repository's `UnityProject/Assets` folder into that project's root `Assets` folder. Keep the repository's subfolders intact.
5. Confirm the Unity UI package is available because the runtime uses `UnityEngine.UI`.

## Generate prototype scenes

1. Open the project in the Unity Editor.
2. Wait for scripts to compile. Resolve any Editor Console errors before continuing.
3. Use the top menu: `DEAD ZONE > Build Prototype Scenes`.
4. The tool generates:
   - `Assets/Scenes/MainMenu.unity`
   - `Assets/Scenes/Outbreak.unity`
   - `Assets/Prefabs/Infected.prefab`
   - Build Settings entries for both scenes.
5. Open `Assets/Scenes/Outbreak.unity` and press Play.

The generated scene is a graybox prototype. It uses built-in primitive meshes and simple UI so gameplay wiring can be tested before custom art and audio are added.

## Android packaging

1. In Build Settings, select Android and confirm MainMenu is first and Outbreak is second.
2. In Player Settings, use a unique application identifier and a landscape orientation.
3. Select ARM64 for current Android devices.
4. Build an APK and install it on a physical Android device.
5. Test touch movement, looking, resource collection, infected contact, pause/resume, mission extraction, and game-over handling.

## Known limitations

- This repository does not yet include a Unity Editor version pin or Unity license for automated Unity builds.
- The Editor scene builder has been committed but has not yet been executed in a Unity Editor here.
- The infected fallback movement is direct-line movement when there is no baked NavMesh; it does not route around walls.
- The generated scene uses prototype primitive art and placeholder UI.
- No APK has been built or device-tested.
