#!/usr/bin/env python3
"""Generate a deterministic Unity StreamingAssets supply placement manifest."""

from __future__ import annotations

import argparse
import json
import random
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]


def build_manifest(seed: int, scrap: int, food: int, medicine: int) -> dict:
    rng = random.Random(seed)
    entries = []
    counts = {"Scrap": scrap, "Food": food, "Medicine": medicine}

    for supply_type, count in counts.items():
        for index in range(count):
            entries.append(
                {
                    "id": f"{supply_type.lower()}-{index + 1:03d}",
                    "type": supply_type,
                    "amount": 1,
                    "position": {
                        "x": round(rng.uniform(-18.0, 18.0), 2),
                        "y": 0.45,
                        "z": round(rng.uniform(-18.0, 18.0), 2),
                    },
                }
            )

    rng.shuffle(entries)
    return {"version": 1, "supplies": entries}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--output",
        type=Path,
        default=ROOT / "UnityProject/Assets/StreamingAssets/supply_manifest.json",
    )
    parser.add_argument("--seed", type=int, default=20261211)
    parser.add_argument("--scrap", type=int, default=5)
    parser.add_argument("--food", type=int, default=2)
    parser.add_argument("--medicine", type=int, default=2)
    args = parser.parse_args()

    if min(args.scrap, args.food, args.medicine) < 0:
        parser.error("supply counts cannot be negative")

    manifest = build_manifest(args.seed, args.scrap, args.food, args.medicine)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(
        json.dumps(manifest, indent=2) + "\n",
        encoding="utf-8",
    )
    print(f"Wrote {len(manifest['supplies'])} supply placements to {args.output}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
