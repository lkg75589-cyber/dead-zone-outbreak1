#!/usr/bin/env python3
"""Static repository checks; this does not compile or run Unity/C# code."""

from pathlib import Path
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
    "UnityProject/Assets/Scripts/Core/GameFlowManager.cs",
    "UnityProject/Assets/Scripts/Core/SettingsController.cs",
    "UnityProject/Assets/Scripts/World/ResourceInventory.cs",
    "UnityProject/Assets/Scripts/World/ResourcePickup.cs",
    "UnityProject/Assets/Scripts/World/MissionController.cs",
]

missing = [path for path in REQUIRED_FILES if not (ROOT / path).is_file()]
if missing:
    print("Missing required project files:")
    for path in missing:
        print(f" - {path}")
    sys.exit(1)

print(f"Repository source check: OK ({len(REQUIRED_FILES)} required files)")
print("Note: this check does not compile C# or build an Android APK.")
