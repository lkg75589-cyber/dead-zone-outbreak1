# Menu, game flow, and settings setup

## Scene arrangement

Create two scenes and add them to Build Settings in this order:
1. MainMenu
2. Outbreak

Add one GameFlowManager to each scene. Set Main Menu Scene to MainMenu and Gameplay Scene to Outbreak in the Inspector.

## MainMenu scene

Create a Canvas and EventSystem. Under the Canvas create:
- MainMenuPanel with Start, Settings, and Exit buttons.
- SettingsPanel with a master-volume Slider, look-sensitivity Slider, quality Dropdown, and Back button.

Add GameFlowManager to a scene object and assign MainMenuPanel and SettingsPanel. Leave PausePanel, GameOverPanel, VictoryPanel, and HudRoot unassigned in this scene.

Button OnClick connections:
- Continue -> GameFlowManager.StartGame
- New Run -> GameFlowManager.StartNewGame
- Settings -> GameFlowManager.ShowSettings
- Exit -> GameFlowManager.QuitGame
- Back -> GameFlowManager.BackFromSettings

Add SettingsController to a scene object. Assign the three controls. Set the volume slider range to 0..1 and sensitivity range to 0.2..3.

## Outbreak scene

Create a Canvas and EventSystem. Add:
- HudRoot with a Pause button, objective Text, and inventory Text.
- PausePanel with Resume, Settings, Restart, and Main Menu buttons.
- SettingsPanel with the same three settings controls and a Back button.
- GameOverPanel with Restart and Main Menu buttons.
- VictoryPanel with a completion message and Main Menu button.

Assign all panels to GameFlowManager. Connect buttons:
- Pause -> PauseGame
- Resume -> ResumeGame
- Settings -> ShowSettings
- Back -> BackFromSettings
- Restart -> RestartLevel
- Main Menu -> ReturnToMainMenu

## Settings

Settings persist in PlayerPrefs. Audio controls AudioListener.volume, quality uses configured Unity quality levels, and look sensitivity is applied to the active PlayerMotor and read by PlayerMotor when the gameplay scene loads.

## Game flow

- PlayerHealth automatically requests the GameOver state when health reaches zero.
- MissionController requests the Victory state after the player has collected enough supplies and entered extraction.
- GameFlowManager restores Time.timeScale when leaving a scene or destroying the manager.

## Important limitations

The scripts need actual Canvas objects, scene references, and Inspector wiring. The source repository does not yet contain generated Unity scenes, prefabs, or a verified Android build. Test scene transitions and gameplay in the Unity Editor before packaging an APK.
