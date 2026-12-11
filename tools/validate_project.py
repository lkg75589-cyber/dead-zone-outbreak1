#!/usr/bin/env python3
"""Static repository checks; this does not compile or run Unity/C# code."""

from pathlib import Path
import json
import sys

ROOT = Path(__file__).resolve().parents[1]
REQUIRED_FILES = [
    "README.md",
    "docs/ARCHITECTURE.md",
    "docs/GAME_DESIGN.md",
    "UnityProject/ProjectSettings/ProjectVersion.txt",
    "UnityProject/Packages/manifest.json",
    "UnityProject/Assets/Editor/PrototypeSceneBuilder.cs",
    "UnityProject/Assets/Editor/DeadZoneBuildCommand.cs",
    "UnityProject/Assets/Scripts/Player/PlayerMotor.cs",
    "UnityProject/Assets/Scripts/Player/PlayerHealth.cs",
    "UnityProject/Assets/Scripts/UI/HealthReadout.cs",
    "UnityProject/Assets/Scripts/Player/MobileTouchSurface.cs",
    "UnityProject/Assets/Scripts/Enemies/InfectedChaser.cs",
    "UnityProject/Assets/Scripts/Enemies/InfectedWaveDirector.cs",
    "UnityProject/Assets/Scripts/Core/GameFlowManager.cs",
    "UnityProject/Assets/Scripts/Core/SettingsController.cs",
    "UnityProject/Assets/Scripts/Core/RunSaveSystem.cs",
    "UnityProject/Assets/Scripts/World/ResourceInventory.cs",
    "UnityProject/Assets/Scripts/World/ResourcePickup.cs",
    "UnityProject/Assets/Scripts/World/SupplyManifestLoader.cs",
    "UnityProject/Assets/Scripts/World/MissionController.cs",
    "tools/generate_supply_manifest.py",
    "UnityProject/Assets/StreamingAssets/supply_manifest.json",
]

missing = [path for path in REQUIRED_FILES if not (ROOT / path).is_file()]
if missing:
    print("Missing required project files:")
    for path in missing:
        print(f" - {path}")
    sys.exit(1)

manifest_path = ROOT / "UnityProject/Assets/StreamingAssets/supply_manifest.json"
try:
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
except (OSError, json.JSONDecodeError) as error:
    print(f"Invalid supply manifest: {error}")
    sys.exit(1)

if manifest.get("version") != 1 or not isinstance(manifest.get("supplies"), list):
    print("Supply manifest must contain version=1 and a supplies array.")
    sys.exit(1)

for index, entry in enumerate(manifest["supplies"]):
    if entry.get("type") not in {"Scrap", "Food", "Medicine"}:
        print(f"Invalid supply type at entry {index}.")
        sys.exit(1)
    if not isinstance(entry.get("amount"), int) or entry["amount"] < 1:
        print(f"Invalid amount at entry {index}.")
        sys.exit(1)
    position = entry.get("position", {})
    if not all(axis in position for axis in ("x", "y", "z")):
        print(f"Missing position axis at entry {index}.")
        sys.exit(1)

version_text = (ROOT / "UnityProject/ProjectSettings/ProjectVersion.txt").read_text(encoding="utf-8")
if "6000.6.12f1" not in version_text:
    print("Unity Editor version pin does not match the documented version.")
    sys.exit(1)

package_manifest = json.loads(
    (ROOT / "UnityProject/Packages/manifest.json").read_text(encoding="utf-8")
)
if package_manifest.get("dependencies", {}).get("com.unity.ugui") != "2.0.0":
    print("Unity UI package dependency is missing or has an unexpected version.")
    sys.exit(1)

health = (ROOT / "UnityProject/Assets/Scripts/Player/PlayerHealth.cs").read_text(encoding="utf-8")
health_ui = (ROOT / "UnityProject/Assets/Scripts/UI/HealthReadout.cs").read_text(encoding="utf-8")
chaser = (ROOT / "UnityProject/Assets/Scripts/Enemies/InfectedChaser.cs").read_text(encoding="utf-8")
spawner = (ROOT / "UnityProject/Assets/Scripts/Enemies/InfectedWaveDirector.cs").read_text(encoding="utf-8")
mission = (ROOT / "UnityProject/Assets/Scripts/World/MissionController.cs").read_text(encoding="utf-8")
resource_pickup = (ROOT / "UnityProject/Assets/Scripts/World/ResourcePickup.cs").read_text(encoding="utf-8")
build_command = (ROOT / "UnityProject/Assets/Editor/DeadZoneBuildCommand.cs").read_text(encoding="utf-8")
game_flow = (ROOT / "UnityProject/Assets/Scripts/Core/GameFlowManager.cs").read_text(encoding="utf-8")
save_system = (ROOT / "UnityProject/Assets/Scripts/Core/RunSaveSystem.cs").read_text(encoding="utf-8")

if "Save()" not in save_system or "Application.persistentDataPath" not in save_system or "DeleteStoredRun()" not in save_system:
    print("Local run persistence markers are missing.")
    sys.exit(1)
if "HealthChanged" not in health or "playerHealth.HealthChanged += UpdateHealth" not in health_ui:
    print("Player health and HUD event wiring do not match.")
    sys.exit(1)
if "SetTarget(" not in chaser or "chaser.SetTarget(playerTarget)" not in spawner:
    print("Infected spawner and chase target interface do not match.")
    sys.exit(1)
if "gameFlow.CompleteMission()" not in mission or "CompleteMission()" not in game_flow:
    print("Mission completion is not connected to the game flow manager.")
    sys.exit(1)
if "RunSaveSystem.DeleteStoredRun()" not in game_flow or "StartNewGame()" not in game_flow:
    print("New-run action is not connected to save reset.")
    sys.exit(1)
if "BuildAndroid()" not in build_command or 'MenuItem("DEAD ZONE/Build Android APK")' not in build_command:
    print("Local Android APK build command is missing.")
    sys.exit(1)
if "AddComponent<Rigidbody>()" not in resource_pickup or "body.isKinematic = true" not in resource_pickup:
    print("Supply pickup trigger physics setup is missing.")
    sys.exit(1)
if "AddComponent<Rigidbody>()" not in mission or "body.isKinematic = true" not in mission:
    print("Extraction trigger physics setup is missing.")
    sys.exit(1)

print(f"Repository source check: OK ({len(REQUIRED_FILES)} required files)")
print(f"Supply manifest check: OK ({len(manifest['supplies'])} placements)")
print("Unity integration markers: OK")
print("Note: these checks do not compile C# or build an Android APK.")
