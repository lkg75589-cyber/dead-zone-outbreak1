# Supply objective and extraction setup

## Player

On the Player root object, add:
- CharacterController
- PlayerMotor
- PlayerHealth
- ResourceInventory

The player camera must be assigned to PlayerMotor.cameraPivot or tagged MainCamera.

## Supply pickups

Create pickup GameObjects with a visible mesh and a Collider set as Trigger. Add ResourcePickup and choose the supply type and amount in the Inspector.

Prototype objective:
- Place at least three Scrap pickups.
- Place at least one Medicine pickup.
- Food pickups are optional and can be used for later survival mechanics.

The pickup script finds ResourceInventory on the entering player or one of its parents, adds the configured amount, then removes the pickup.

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

## Defeat condition

PlayerHealth reduces health from contact damage. When health reaches zero, it calls GameFlowManager.ShowGameOver automatically. Assign an optional onDefeated UnityEvent for additional scene-local effects.

## Test checklist

- [ ] Collect a scrap pickup; scrap count increments.
- [ ] Collect a medicine pickup; medicine count increments.
- [ ] Enter extraction before meeting requirements; mission does not complete.
- [ ] Collect enough supplies and enter extraction; Victory panel appears.
- [ ] Allow infected contact damage to reduce health to zero; GameOver panel appears.

This setup guide describes the wiring needed in Unity. It is not evidence that these tests have been run yet.
