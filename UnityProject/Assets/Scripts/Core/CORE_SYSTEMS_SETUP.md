# Menu, game flow, and settings setup

## Scene arrangement

Create two scenes and add them to Build Settings in this order:
1. MainMenu
2. Outbreak

Add one GameFlowManager to each scene. Assign the gameplay scene name as Outbreak.

## MainMenu scene

Create a Canvas and EventSystem. Under the Canvas create:
- MainMenuPanel with Start, Settings, and Exit buttons.
- SettingsPanel with a master-volume Slider, look-sensitivity Slider, quality Dropdown, and Back button.

Add GameFlowManager to a scene object and assign MainMenuPanel and SettingsPanel. Leave PausePanel, GameOverPanel, and HudRoot unassigned in this scene.

Button OnClick connections:
- Start -> GameFlowManager.StartGame
- Settings -> GameFlowManager.ShowSettings
- Exit -> GameFlowManager.QuitGame
- Back -> GameFlowManager.BackFromSettings

Add SettingsController to a scene object. Assign the three controls. Set the volume slider range to 0..1 and sensitivity range to 0.2..3.

## Outbreak scene

Create a Canvas and EventSystem. Add:
- HudRoot with a Pause button.
- PausePanel with Resume, Settings, Restart, and Main Menu buttons.
- SettingsPanel with the same three settings controls and a Back button.
- GameOverPanel with Restart and Main Menu buttons.

Assign these panels to GameFlowManager. Connect buttons:
- Pause -> PauseGame
- Resume -> ResumeGame
- Settings -> ShowSettings
- Back -> BackFromSettings
- Restart -> RestartLevel
- Main Menu -> ShowMainMenu

If Main Menu should load the MainMenu scene rather than only show its panel, use a dedicated scene-loading button/script or extend the flow manager before shipping.

## Current implementation limits

- Settings persist locally using PlayerPrefs.
- Audio slider controls AudioListener.volume.
- Quality dropdown uses Unity's configured quality levels.
- Sensitivity is exposed by SettingsController.LookSensitivity; connect it to PlayerMotor.touchLookSensitivity or a shared settings service for runtime application.
- GameOverPanel is exposed through ShowGameOver, but health depletion is not automatically connected yet.
- These scripts require actual Canvas objects and Inspector references. Uploading scripts does not create the visual scene automatically.
- Test pause/resume, scene loading, and settings persistence in the Unity Editor before Android packaging.
