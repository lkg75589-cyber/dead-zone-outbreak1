# Unity project setup and Android APK build

## Project version

The project root is this folder: `UnityProject`.
The pinned Editor version is `6000.6.12f1`. The project uses Unity UI package `com.unity.ugui` version `2.0.0`.

## Open the project

1. Install Unity Hub.
2. In Unity Hub, choose **Add > Add project from disk**.
3. Select the repository's `UnityProject` folder.
4. Install/open Editor version `6000.6.12f1`.
5. Add these modules to that Editor installation:
   - Android Build Support
   - Android SDK & NDK Tools
   - OpenJDK
6. Open the project and allow Unity Package Manager to resolve the UI package.
7. Wait for scripts to compile. Resolve any Console errors before continuing.

## Generate prototype scenes

The scene builder creates:
- `Assets/Scenes/MainMenu.unity`
- `Assets/Scenes/Outbreak.unity`
- `Assets/Prefabs/Infected.prefab`
- Build Settings entries for both scenes.

Use the Unity menu **DEAD ZONE > Build Prototype Scenes** to generate the scenes only.

The generated scene is a graybox prototype. It uses built-in primitive meshes and simple UI so gameplay wiring can be tested before custom art and audio are added. It includes an event-driven health readout and a local run-save component on the player.

The run save stores player position, health, and scrap/food/medicine totals in `Application.persistentDataPath/dead_zone_outbreak_save.json`. It saves when the app loses focus, is paused by the operating system, or the player object is disabled. Loading occurs when the Outbreak scene starts. A defeated run is not written over the last valid save.

## Build an APK locally

This is the simplest route because it uses the Unity license already activated in your own Unity Hub account and does not require putting account credentials into GitHub.

1. Open this project in Unity Editor `6000.6.12f1`.
2. Confirm the Android Build Support, SDK & NDK Tools, and OpenJDK modules are installed.
3. Wait for Unity to finish importing and compiling. Fix any Console errors.
4. From the Unity top menu select **DEAD ZONE > Build Android APK**.
5. The command generates the scenes, configures ARM64, then builds an APK.
6. The output path is `UnityProject/Build/Android/DEAD_ZONE_OUTBREAK.apk`.

## Optional: build on GitHub Actions

The workflow is `.github/workflows/android-apk.yml`. GitHub Actions needs a Unity Personal license activated for CI. GameCI's current activation documentation asks for these repository Actions secrets:
- `UNITY_LICENSE`: contents of the activated Unity `.ulf` file.
- `UNITY_EMAIL`: the Unity account email.
- `UNITY_PASSWORD`: the Unity account password.

Add secrets only in GitHub **Settings > Secrets and variables > Actions**. Do not paste them into chat, commit them to the repository, or put them in a normal text file. The workflow will stop before Unity starts if they are absent. If you do not want to provide account credentials to a third-party CI action, use the local build steps above instead.

After adding the secrets, open the repository's **Actions** tab, select **Android APK**, and choose **Run workflow**. A successful run uploads an artifact named `dead-zone-outbreak-apk`.

## Current limitations

- The Editor scene builder and Android build command are committed but have not yet been executed by a Unity Editor in this development session.
- The generated scene is prototype graybox art and placeholder UI, not a finished commercial-quality world.
- The infected fallback movement is direct-line movement when there is no baked NavMesh; it does not route around walls.
- GitHub Actions source checks validate repository files and Python tools only. The Android build workflow requires the Unity secrets above.
- No APK has been built or device-tested yet.
