# Unity 6 project setup and Android prototype build

## Project version

The project root is this folder: `UnityProject`.
The pinned Editor version is Unity `6000.6.12f1` (Unity 6.7 LTS). The project uses the Unity UI package `com.unity.ugui` version `2.0.0`.

## Open the project

1. Install Unity Hub.
2. In Unity Hub, choose **Add > Add project from disk**.
3. Select the repository's `UnityProject` folder.
4. Install/open the pinned Editor version shown by Hub.
5. In Unity Hub's installation modules, make sure these are installed:
   - Android Build Support
   - Android SDK & NDK Tools
   - OpenJDK
6. Open the project and allow Unity Package Manager to resolve the UI package.
7. Wait for scripts to compile. Resolve any Console errors before continuing.

## Generate prototype scenes

1. Use the top menu: `DEAD ZONE > Build Prototype Scenes`.
2. The tool generates:
   - `Assets/Scenes/MainMenu.unity`
   - `Assets/Scenes/Outbreak.unity`
   - `Assets/Prefabs/Infected.prefab`
   - Build Settings entries for both scenes.
3. Open `Assets/Scenes/Outbreak.unity` and press Play.

The generated scene is a graybox prototype. It uses built-in primitive meshes and simple UI so gameplay wiring can be tested before custom art and audio are added. It includes an event-driven health readout and a local run-save component on the player.

The run save stores player position, health, and scrap/food/medicine totals in `Application.persistentDataPath/dead_zone_outbreak_save.json`. It saves when the app loses focus, is paused by the operating system, or the player object is disabled. Loading occurs when the Outbreak scene starts. A defeated run is not written over the last valid save.

## Android packaging

1. In Build Settings, select Android and confirm MainMenu is first and Outbreak is second.
2. In Player Settings, confirm the application identifier is `com.deadzone.outbreak` and orientation is landscape.
3. Select ARM64 for current Android devices.
4. Build an APK and install it on a physical Android device.
5. Test touch movement, looking, resource collection, infected contact, pause/resume, mission extraction, and game-over handling.

## Current limitations

- The Editor scene builder has been committed but has not yet been executed in a Unity Editor in this development session.
- The generated scene is prototype graybox art and placeholder UI, not a finished commercial-quality world.
- The infected fallback movement is direct-line movement when there is no baked NavMesh; it does not route around walls.
- GitHub Actions currently validates source files and Python tooling. It does not compile the Unity project or create an APK.
- No APK has been built or device-tested yet.
