# Infected wave director setup

1. Make an infected prefab with a visible capsule or character model, a collider, and InfectedChaser.
2. Add the prefab to the Project window as a prefab asset.
3. Create at least two empty GameObjects in the Outbreak scene and place them around the test district. Name them SpawnPoint_A, SpawnPoint_B, and so on.
4. Create an empty object named InfectedWaveDirector and add InfectedWaveDirector.cs.
5. Assign the infected prefab and spawn-point transforms in the Inspector.
6. Set Total To Spawn and Spawn Interval. The starter values are six infected with a four-second interval.
7. Leave Begin On Start enabled for the first test.

The spawner assigns the player as each infected target. InfectedChaser uses NavMesh navigation when available and a straight-line movement fallback in a flat test area. The fallback does not avoid walls.

This system is intended for the first compact prototype, not large-scale crowd simulation. Profile performance on the target Android device before increasing counts.
