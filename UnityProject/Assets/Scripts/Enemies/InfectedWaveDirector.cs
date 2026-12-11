using System.Collections;
using UnityEngine;

public sealed class InfectedWaveDirector : MonoBehaviour
{
    [SerializeField] private GameObject infectedPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField, Min(0)] private int totalToSpawn = 6;
    [SerializeField, Min(0.25f)] private float spawnInterval = 4f;
    [SerializeField] private bool beginOnStart = true;
    [SerializeField] private Transform playerTarget;

    private Coroutine spawnRoutine;

    private void Start()
    {
        if (playerTarget == null)
        {
            PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
            if (player != null)
                playerTarget = player.transform;
        }

        if (beginOnStart)
            BeginWaves();
    }

    public void BeginWaves()
    {
        if (spawnRoutine != null || infectedPrefab == null ||
            spawnPoints == null || spawnPoints.Length == 0 || totalToSpawn <= 0)
            return;

        spawnRoutine = StartCoroutine(SpawnSequence());
    }

    private IEnumerator SpawnSequence()
    {
        for (int i = 0; i < totalToSpawn; i++)
        {
            if (playerTarget == null)
                break;

            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject infected = Instantiate(infectedPrefab, point.position, point.rotation);

            InfectedChaser chaser = infected.GetComponent<InfectedChaser>();
            if (chaser != null)
                chaser.SetTarget(playerTarget);

            if (i < totalToSpawn - 1)
                yield return new WaitForSeconds(spawnInterval);
        }

        spawnRoutine = null;
    }

    private void OnDisable()
    {
        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);
        spawnRoutine = null;
    }
}
