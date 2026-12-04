
using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PipeSpawner : MonoBehaviour {
    [Header("Prefab Reference")]
    [SerializeField]
    private PipeMovement pipePrefab;

    [Header("Viewport Settings")]
    [SerializeField]
    private ResponsiveCamera responsiveCamera;

    [SerializeField, Min(0f)]
    private float spawnPadding = 1.6f;

    private float SpawnX => responsiveCamera.RightEdge + spawnPadding;

    [Header("Difficulty Progression")]
    [SerializeField, Min(1)]
    private int pointsPerLevel = 5;

    [SerializeField, Min(1)]
    private int maxDifficultyLevel = 6;

    [Header("Movement Speed")]
    [SerializeField, Min(0.1f)]
    private float initialMoveSpeed = 3.5f;

    [SerializeField, Min(0.1f)]
    private float maximumMoveSpeed = 5f;

    [Header("Pipe Gap")]
    [SerializeField, Min(0.8f)]
    private float initialGapSize = 2.7f;

    [SerializeField, Min(0.8f)]
    private float minimumGapSize = 2.1f;

    [Header("Horizontal Spacing")]
    [SerializeField, Min(2.2f)]
    private float pipeSpacing = 7f;

    [SerializeField, Min(2.2f)]
    private float minimumPipeSpacing = 6.1f;

    [Header("Vertical Variation")]
    [SerializeField, Min(0f)]
    private float verticalSpawnRange = 1.5f;

    [SerializeField, Min(0f)]
    private float maxHeightDifference = 1.25f;

    [SerializeField, Min(0f)]
    private float advancedHeightDifference = 1.55f;

    private PipeMovement lastSpawnedPipe;

    private float previousHeightOffset;

    private float currentMoveSpeed;
    private float currentGapSize;
    private float currentPipeSpacing;
    private float currentHeightDifference;

    public int DifficultyLevel { get; private set; }

    public float CurrentMoveSpeed => currentMoveSpeed;

    public event Action DifficultyIncreased;

    private void Awake() {
        ApplyDifficultyLevel(0);

        enabled = false;
    }

    private void FixedUpdate() {
        if (lastSpawnedPipe == null) {
            SpawnPipePair(GetNextHeightOffset(), SpawnX);
            return;
        }

        float nextSpawnX =
            lastSpawnedPipe.PositionX + currentPipeSpacing;

        while (nextSpawnX <= SpawnX) {
            SpawnPipePair(
                GetNextHeightOffset(),
                nextSpawnX
            );

            nextSpawnX =
                lastSpawnedPipe.PositionX + currentPipeSpacing;
        }
    }

    private float GetNextHeightOffset() {
        float minHeight = Mathf.Max(
            -verticalSpawnRange,
            previousHeightOffset -
            currentHeightDifference
        );

        float maxHeight = Mathf.Min(
            verticalSpawnRange,
            previousHeightOffset +
            currentHeightDifference
        );

        return Random.Range(minHeight, maxHeight);
    }

    private void SpawnPipePair(
     float heightOffset,
     float spawnX) {
        Vector3 spawnPosition = new Vector3(
            spawnX,
            transform.position.y + heightOffset,
            transform.position.z
        );

        lastSpawnedPipe = Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity,
            transform
        );

        lastSpawnedPipe.SetViewport(responsiveCamera);
        lastSpawnedPipe.SetGapSize(currentGapSize);
        lastSpawnedPipe.SetMoveSpeed(currentMoveSpeed);

        previousHeightOffset = heightOffset;
    }

    public void StartSpawning() {
        if (enabled)
            return;

        if (pipePrefab == null ||
            !pipePrefab.HasGapReferences ||
            responsiveCamera == null ||
            !responsiveCamera.isActiveAndEnabled ||
            responsiveCamera.VisibleWidth <= 0f) {
            Debug.LogError(
                "PipeSpawner configuration is invalid.",
                this
            );

            return;
        }

        ApplyDifficultyLevel(0);

        previousHeightOffset = 0f;

        SpawnPipePair(0f, SpawnX);

        enabled = true;
    }

    public void StopSpawning() {
        enabled = false;

        foreach (Transform pipe in transform) {
            if (pipe.TryGetComponent(
                out PipeMovement movement)) {
                movement.enabled = false;
            }
        }
    }

    public void UpdateDifficulty(int score) {
        if (!enabled)
            return;

        int newLevel = Mathf.Clamp(
            score / pointsPerLevel,
            0,
            maxDifficultyLevel
        );

        if (newLevel <= DifficultyLevel)
            return;

        ApplyDifficultyLevel(newLevel);

        UpdateActivePipeSpeeds();

        DifficultyIncreased?.Invoke();
    }

    private void ApplyDifficultyLevel(int level) {
        DifficultyLevel = level;

        float progress =
            (float)level / maxDifficultyLevel;

        currentMoveSpeed = Mathf.Lerp(
            initialMoveSpeed,
            maximumMoveSpeed,
            progress
        );

        currentGapSize = Mathf.Lerp(
            initialGapSize,
            minimumGapSize,
            progress
        );

        currentPipeSpacing = Mathf.Lerp(
            pipeSpacing,
            minimumPipeSpacing,
            progress
        );

        currentHeightDifference = Mathf.Lerp(
            maxHeightDifference,
            advancedHeightDifference,
            progress
        );
    }

    private void UpdateActivePipeSpeeds() {
        foreach (Transform pipe in transform) {
            if (pipe.TryGetComponent(
                out PipeMovement movement)) {
                movement.SetMoveSpeed(currentMoveSpeed);
            }
        }
    }
}
