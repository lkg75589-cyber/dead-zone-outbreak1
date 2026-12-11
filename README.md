# DEAD ZONE: OUTBREAK

An Android-first, first-person 3D survival game prototype.

## Runtime direction

- Unity + C#: primary game runtime.
- C/C++: optional native modules only when profiling proves a performance benefit.
- Python: offline content tools, validation, and build helpers.
- HTML/CSS/JavaScript: optional companion tools, not required by the Android game.
- GDScript: separate Godot experiment only; not mixed into the Unity runtime.

The project deliberately does not force every language into the same game process. Each technology must have a real job.

## Current source systems

- First-person movement with keyboard/mouse fallback.
- Android touch movement and look input components.
- Player health and defeat flow.
- Basic infected pursuit and contact damage.
- Health pickups and a resource inventory for scrap, food, and medicine.
- A supply-collection objective and extraction trigger.
- Main menu, pause, settings, restart, game-over, and victory state controllers.
- Python repository structure validation.

## First playable slice

Explore one compact abandoned district, collect at least three scrap units and one medicine supply, then reach the extraction zone while avoiding infected.

## Progress and limits

This repository contains source code and setup documentation. Unity scenes, prefabs, art/audio assets, and an installable APK are not yet generated or tested. Some systems still require Unity Inspector wiring as described in the setup guides.

No APK is described as ready until a real build has completed and has been tested on an Android device.
