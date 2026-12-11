# Architecture

## Target
Android-first, landscape, first-person 3D survival game. The first milestone is a small playable prototype, not an open-world release.

## Runtime
- Unity + C#: owns scenes, gameplay state, player controls, UI, audio, save data, and enemy behavior.
- C/C++: optional native plugins only after profiling identifies a CPU-bound task that benefits from native code. They must expose a narrow C ABI and have Android ABI builds before being enabled.
- Python: offline development utilities, validation, and content-pipeline scripts.
- HTML/CSS/JavaScript: optional external companion tools only; not required to run the Android game.
- GDScript: separate Godot learning/prototype path only. It will not be mixed into the Unity runtime.

## Initial gameplay loop
Explore a compact abandoned district -> collect supplies -> avoid or outmaneuver infected -> reach a safe point -> save progress.

## First playable milestone
1. Main menu and settings shell.
2. One small test level.
3. Touch movement and camera look.
4. One basic infected AI with patrol/chase/attack states.
5. Player health and simple resource pickup.
6. Pause and restart.
7. Android build and device testing.

## Performance constraints
- Use low-poly environment art and baked lighting initially.
- Pool repeated enemies and effects.
- Avoid expensive per-frame allocations.
- Use configurable quality levels and test on a real Android device.
- Set a frame-rate target only after measuring on target hardware.

## Native plugin boundary
No gameplay feature depends on native C/C++ in the first milestone. Native modules must be optional, documented, tested on Android, and have a managed C# fallback.
