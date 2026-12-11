#!/usr/bin/env python3
"""Validate the expected starter layout without requiring Unity."""

from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
REQUIRED = [
    "README.md",
    "docs/ARCHITECTURE.md",
    "docs/GAME_DESIGN.md",
    "UnityProject/Assets/Scripts",
]

missing = [item for item in REQUIRED if not (ROOT / item).exists()]
if missing:
    print("Missing project paths:")
    for item in missing:
        print(f" - {item}")
    sys.exit(1)

print("Starter repository structure: OK")
