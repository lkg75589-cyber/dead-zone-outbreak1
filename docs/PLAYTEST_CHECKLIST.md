# First playable slice — test checklist

Do not mark the prototype as playable until these checks have been completed in the Unity Editor and on an Android device.

## Unity Editor smoke test

- [ ] Open `UnityProject` with the pinned Unity Editor.
- [ ] Confirm Package Manager resolves `com.unity.ugui`.
- [ ] Confirm the Console has no compile errors.
- [ ] Run `DEAD ZONE > Build Prototype Scenes`.
- [ ] Confirm MainMenu and Outbreak appear in Build Settings.
- [ ] Open MainMenu and press Play.
- [ ] Confirm Continue loads Outbreak.
- [ ] Confirm New Run removes the existing local run save before loading Outbreak.

## Gameplay loop

- [ ] Confirm the player can move with WASD and look with the mouse in the Editor.
- [ ] Confirm the health readout starts at 100.
- [ ] Confirm supply pickups increment the matching inventory total.
- [ ] Confirm the objective text shows the required supply totals.
- [ ] Confirm extraction is rejected before the objective requirements are met.
- [ ] Confirm extraction enters the Victory state after collecting the required supplies.
- [ ] Confirm infected approach the player in the open test area.
- [ ] Confirm infected stop moving and stop applying contact damage while paused.
- [ ] Confirm contact damage updates the health readout.
- [ ] Confirm zero health enters the GameOver state.
- [ ] Confirm Pause, Resume, Settings, Restart, and Main Menu controls work.

## Save and restore

- [ ] Collect supplies and move away from the spawn point.
- [ ] Pause or move the app out of focus so a save is written.
- [ ] Return to the game and confirm position, health, and supply counts restore.
- [ ] Choose New Run and confirm saved position and collected supplies are cleared.
- [ ] Confirm a defeated run does not overwrite the last valid save.

## Android device test

- [ ] Build a development APK for ARM64.
- [ ] Install on a physical Android device.
- [ ] Confirm landscape orientation.
- [ ] Confirm left-side touch movement works.
- [ ] Confirm right-side touch look works at the same time as movement.
- [ ] Confirm HUD buttons remain tappable and controls are disabled while menus are open.
- [ ] Record device model, Android version, frame rate, memory use, and any Console/player log errors.

## Evidence record

For each test session, record:
- Unity Editor version
- Build identifier or commit SHA
- Android device and OS
- Pass/fail for each section
- Reproduction steps for any failure

This checklist is a test plan, not a claim that the checks have already passed.
