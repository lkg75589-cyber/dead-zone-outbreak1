# DEAD ZONE: ISLAND SURVIVAL — 3D Android Edition

A first-person mobile island survival prototype made for Android landscape mode.

## Visual and gameplay target

- Bright tropical island with procedural grassy terrain, sandy shoreline and surrounding water.
- CC0 Kenney palm and oak models, imported boulders arranged as a natural valley, instanced grass clumps, a small pond and a wandering rabbit.
- First-person camera with a 102° horizontal field of view, smaller corner-positioned hands, touch movement/look controls, sprint, jump and contextual gather action.
- Health, hunger and thirst meters, resource slots, level/XP, coins and a pause panel.
- Collect driftwood, stone, berries, coconuts and plant fibre. Drink from the pond and eat berries to restore hunger.
- No network access is needed while playing.

## Project

The Godot 4.6 project is in this directory. It uses the GL Compatibility renderer and ARM64 Android export.

The procedural island ground is based on **LiteTerrain** by MrKrob00 (MIT License), with project-specific changes to the generator and island mask. The MIT license is included in `addons/lite_terrain/LICENSE`.

## Build

The repository workflow `Android 3D APK` builds a debug APK using the Godot CI container, without Unity or a local computer.

The output artifact is named `DEAD-ZONE-OUTBREAK-3D-APK`.

## Controls

- Left virtual stick: move.
- Drag on the right half of the screen: look around.
- RUN: sprint.
- JUMP: jump.
- GATHER / DRINK: collect a nearby item or drink near the pond.
- EAT: consume one berry.
