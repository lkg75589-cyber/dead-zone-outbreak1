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
    "UnityProject/Assets/Scripts/Player/PlayerMotor.cs",
    "UnityProject/Assets/Scripts/Player/PlayerHealth.cs",
    "UnityProject/Assets/Scripts/Player/MobileTouchSurface.cs",
    "UnityProject/Assets/Scripts/Enemies/InfectedChaser.cs",
    "UnityProject/Assets/Scripts/Enemies/InfectedWaveDirector.cs",
    "UnityProject/Assets/Scripts/Core/GameFlowManager.cs",
    "UnityProject/Assets/Scripts/Core/SettingsController.cs",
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

print(f"Repository source check: OK ({len(REQUIRED_FILES)} required files)")
print(f"Supply manifest check: OK ({len(manifest['supplies'])} placements)")
print("Note: these checks do not compile C# or build an Android APK.")
