# DEAD ZONE: OUTBREAK

An Android-first, first-person 3D survival game prototype.

## Runtime direction

- Unity Editor `6000.6.12f1` + C#: primary game runtime.
- Python: deterministic supply-placement generation and repository validation.
- C/C++: optional native modules only when profiling proves a real performance benefit.
- HTML/CSS/JavaScript: optional companion tools, not required by the Android game.
- GDScript: separate Godot experiment only; not mixed into the Unity runtime.

The project deliberately does not force every language into the same game process. Each technology must have a real job.

## Current source systems

- First-person movement with keyboard/mouse fallback.
- Android touch movement and look input components.
- Player health, an on-screen health readout, and automatic defeat flow.
- Local run save and restore for player position, health, and collected supplies.
- Basic infected pursuit and timed spawning.
- Health pickups and inventory for scrap, food, and medicine.
- A supply-collection objective and extraction trigger.
- Main menu with Continue/New Run choices, pause, settings, restart, game-over, and victory state controllers.
- Python generator that writes JSON supply placements.
- C# StreamingAssets loader that reads the generated supply manifest.
- Unity Editor tool that generates the MainMenu and Outbreak prototype scenes, UI panels, test arena, player, infected prefab, supply loader, and spawn points.
- Unity Editor command to generate and build an Android ARM64 APK.
- GitHub Actions source checks and an optional APK workflow.

## First playable slice

Explore a compact abandoned district, gather at least three scrap units and one medicine supply, then reach extraction while avoiding infected.

## Build and verification status

The Unity project root is `UnityProject/`, pinned to Editor `6000.6.12f1`. The source and Editor scene-generation/build tools are committed. The Editor tools have not yet been executed in a Unity Editor in this development session, and the generated scenes have not been compiled or played.

GitHub Actions source checks validate repository contents and Python content tooling only; they do not compile C# or build an APK. The cloud APK workflow requires a Unity Personal license and GitHub Actions secrets. No APK is described as ready until a real Unity Android build completes and is tested on a device.
