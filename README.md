# DEAD ZONE: OUTBREAK

An Android-first 3D zombie-survival game project.

## Project direction

- Target: Android APK
- Perspective: first-person
- Primary engine and gameplay layer: Unity with C#
- Native performance modules: C/C++ only where profiling demonstrates a real need
- Python: development tools, asset/data pipelines, and automated validation
- HTML/CSS/JavaScript: optional companion tools or web-based interfaces, not a required runtime dependency
- Godot/GDScript: documented as an alternative prototype path, not mixed into the Unity runtime

## Development principles

1. Build a small, playable vertical slice before expanding the world.
2. Keep Android performance, memory use, touch controls, and storage limits in scope from the beginning.
3. Avoid adding languages or native modules without a concrete purpose.
4. Keep third-party assets and dependencies licensed and documented.
5. Never describe a build as installable until the APK has been produced and tested.

## Planned milestones

- [ ] Architecture and repository structure
- [ ] Unity project baseline and Android build configuration
- [ ] Player movement, camera, and touch controls
- [ ] One test environment and basic zombie behavior
- [ ] Interaction, inventory, and resource loop
- [ ] Audio, UI, save system, and optimization
- [ ] Automated validation and Android APK build
- [ ] Device testing and release packaging

## Repository status

This repository currently contains the project plan. The playable game and APK are not built yet.
