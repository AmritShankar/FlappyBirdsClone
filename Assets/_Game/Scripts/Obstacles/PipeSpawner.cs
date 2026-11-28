
using UnityEngine;

public class PipeSpawner : MonoBehaviour {
    [SerializeField]
    private PipeMovement pipePrefab;

    [Header("Spawn Settings")]
    [SerializeField, Min(0.1f)]
    private float spawnInterval = 2f;

    [SerializeField, Min(0f)]
    private float verticalSpawnRange = 1.5f;

    [SerializeField, Min(0f)]
    private float maxHeightDifference = 1.25f;

    private float timeUntilNextSpawn;
    private float previousHeightOffset;

    private void Awake() {
        enabled = false;
    }

    private void Update() {
        timeUntilNextSpawn -= Time.deltaTime;

        if (timeUntilNextSpawn > 0f)
            return;

        float heightOffset = GetNextHeightOffset();

        SpawnPipePair(heightOffset);

        timeUntilNextSpawn = spawnInterval;
    }

    private float GetNextHeightOffset() {
        // Restrict the next height using both world bounds
        // and the previous obstacle's height.
        float minHeight = Mathf.Max(
            -verticalSpawnRange,
            previousHeightOffset - maxHeightDifference
        );

        float maxHeight = Mathf.Min(
            verticalSpawnRange,
            previousHeightOffset + maxHeightDifference
        );

        return Random.Range(minHeight, maxHeight);
    }

    private void SpawnPipePair(float heightOffset) {
        Vector3 spawnPosition = transform.position;
        spawnPosition.y += heightOffset;

        Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity,
            transform
        );

        previousHeightOffset = heightOffset;
    }

    public void StartSpawning() {
        if (pipePrefab == null) {
            Debug.LogError("Pipe prefab is not assigned.", this);
            return;
        }

        SpawnPipePair(0f);

        timeUntilNextSpawn = spawnInterval;
        enabled = true;
    }

    public void StopSpawning() {
        enabled = false;

        foreach (Transform pipe in transform) {
            if (pipe.TryGetComponent(out PipeMovement movement)) {
                movement.enabled = false;
            }
        }
    }
}
