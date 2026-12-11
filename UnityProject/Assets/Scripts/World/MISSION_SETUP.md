# Supply objective, pickups, and extraction setup

## Player

On the Player root object, add:
- CharacterController
- PlayerMotor
- PlayerHealth
- ResourceInventory

The player camera must be assigned to PlayerMotor.cameraPivot or tagged MainCamera.

## Generated supplies

The game can load supply placements from:
`Assets/StreamingAssets/supply_manifest.json`

Attach SupplyManifestLoader to an active scene object. The loader reads the JSON manifest and creates trigger pickups at the listed positions. The manifest is versioned; the current loader supports version 1.

The manifest is generated with:
`python tools/generate_supply_manifest.py --seed 2026`

The Python tool controls placement data only. Unity's C# SupplyManifestLoader creates the runtime pickup objects and connects them to ResourceInventory.

## Extraction zone

1. Create a visible extraction marker at the end of the test level.
2. Add a BoxCollider and enable Is Trigger.
3. Add MissionController to the same GameObject.
4. Set Required Scrap to 3 and Required Medicine to 1.
5. Assign the player's ResourceInventory and the scene's GameFlowManager.
6. Assign the Objective Text and Inventory Text from the gameplay HUD.

The player must enter the trigger after collecting the required supplies. Entering too early displays a reminder. Once the requirements are met, the mission enters the Victory state.

## HUD

Create two Unity UI Text elements:
- Objective Text: displays the active task or extraction reminder.
- Inventory Text: displays current scrap, food, and medicine totals.

Assign both Text components to MissionController.

## Infected waves

Attach InfectedWaveDirector to a scene object, assign an infected prefab and at least two spawn-point transforms, then set the desired total count and interval. Each spawned infected receives the player's transform as its target.

The infected pursuit script uses NavMeshAgent navigation when placed on a baked NavMesh. In a flat test scene without a baked NavMesh, it uses a simple direct-movement fallback; that fallback does not route around obstacles.

## Defeat condition

PlayerHealth reduces health from contact damage. When health reaches zero, it calls GameFlowManager.ShowGameOver automatically. Assign an optional onDefeated UnityEvent for additional scene-local effects.

## Test checklist

- [ ] Collect a scrap pickup; scrap count increments.
- [ ] Collect a medicine pickup; medicine count increments.
- [ ] Enter extraction before meeting requirements; mission does not complete.
- [ ] Collect enough supplies and enter extraction; Victory panel appears.
- [ ] Allow infected contact damage to reduce health to zero; GameOver panel appears.
- [ ] InfectedWaveDirector spawns the configured number of infected.

This setup guide describes the wiring needed in Unity. It is not evidence that these tests have been run yet.
