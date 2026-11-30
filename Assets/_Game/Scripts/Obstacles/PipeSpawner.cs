
using UnityEngine;

public class PipeSpawner : MonoBehaviour {
    [SerializeField]
    private PipeMovement pipePrefab;

    [Header("Spawn Settings")]
    [SerializeField, Min(0.1f)]
    private float pipeSpacing = 7f;

    [SerializeField, Min(0f)]
    private float verticalSpawnRange = 1.5f;

    [SerializeField, Min(0f)]
    private float maxHeightDifference = 1.25f;

    [Header("Difficulty Settings")]
    [SerializeField, Min(0.1f)]
    private float initialMoveSpeed = 3.5f;

    [SerializeField, Min(1)]
    private int pointsPerLevel = 5;

    [SerializeField, Min(0f)]
    private float speedIncreasePerLevel = 0.25f;

    [SerializeField, Min(0f)]
    private float maxSpeedIncrease = 1.5f;

    private PipeMovement lastSpawnedPipe;
    private float previousHeightOffset;
    private float currentMoveSpeed;
    public float CurrentMoveSpeed => currentMoveSpeed;
    public event System.Action SpeedIncreased;

    private void Awake() {
        enabled = false;
    }

    private void FixedUpdate() {
        if (lastSpawnedPipe != null &&
            transform.position.x - lastSpawnedPipe.PositionX < pipeSpacing) {
            return;
        }

        SpawnPipePair(GetNextHeightOffset());
    }

    private float GetNextHeightOffset() {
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

        lastSpawnedPipe = Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity,
            transform
        );

        lastSpawnedPipe.SetMoveSpeed(currentMoveSpeed);

        previousHeightOffset = heightOffset;
    }

    public void StartSpawning() {
        if (pipePrefab == null) {
            Debug.LogError("Pipe prefab is not assigned.", this);
            return;
        }

        currentMoveSpeed = initialMoveSpeed;

        SpawnPipePair(0f);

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

    public void UpdateDifficulty(int score) {
        if (!enabled)
            return;

        int difficultyLevel = score / pointsPerLevel;

        float speedIncrease = Mathf.Min(
            difficultyLevel * speedIncreasePerLevel,
            maxSpeedIncrease
        );

        float newMoveSpeed = initialMoveSpeed + speedIncrease;

        if (Mathf.Approximately(currentMoveSpeed, newMoveSpeed))
            return;

        bool speedIncreased = newMoveSpeed > currentMoveSpeed;

        currentMoveSpeed = newMoveSpeed;

        // Synchronize active obstacles to preserve their spacing.
        foreach (Transform pipe in transform) {
            if (pipe.TryGetComponent(out PipeMovement movement)) {
                movement.SetMoveSpeed(currentMoveSpeed);
            }
        }

        if (speedIncreased) {
            SpeedIncreased?.Invoke();
        }
    }
}

