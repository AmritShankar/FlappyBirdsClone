
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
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

    [SerializeField, Min(0f)]
    private float despawnPadding = 2.1f;

    [Header("Pool Settings")]
    [SerializeField, Min(1)]
    private int prewarmCount = 10;

    [SerializeField, Min(1)]
    private int maxPoolSize = 16;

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

    private ObjectPool<PipeMovement> pipePool;

    private readonly List<PipeMovement> activePipes =
        new List<PipeMovement>(16);

    private PipeMovement lastSpawnedPipe;

    private float previousHeightOffset;

    private float currentMoveSpeed;
    private float currentGapSize;
    private float currentPipeSpacing;
    private float currentHeightDifference;

    public int DifficultyLevel { get; private set; }

    public float CurrentMoveSpeed => currentMoveSpeed;

    public event Action DifficultyIncreased;

    private float SpawnX =>
        responsiveCamera.RightEdge + spawnPadding;

    private float DespawnX =>
        responsiveCamera.LeftEdge - despawnPadding;

    private void Awake() {
        enabled = false;

        ApplyDifficultyLevel(0);

        if (pipePrefab == null ||
            !pipePrefab.gameObject.activeSelf ||
            !pipePrefab.HasRequiredReferences) {
            Debug.LogError(
                "Pipe prefab configuration is invalid.",
                this
            );

            return;
        }

        InitializePool();
    }

    private void OnDestroy() {
        pipePool?.Clear();
        pipePool = null;

        activePipes.Clear();
        lastSpawnedPipe = null;
    }

    private void FixedUpdate() {
        ReleaseOffscreenPipes();

        if (lastSpawnedPipe == null) {
            SpawnPipePair(
                GetNextHeightOffset(),
                SpawnX
            );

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
                lastSpawnedPipe.PositionX +
                currentPipeSpacing;
        }
    }

    private void InitializePool() {
        int capacity = Mathf.Clamp(
            prewarmCount,
            1,
            Mathf.Max(1, maxPoolSize)
        );

        pipePool = new ObjectPool<PipeMovement>(
            createFunc: CreatePipe,
            actionOnGet: null,
            actionOnRelease: ReturnPipe,
            actionOnDestroy: DestroyPipe,
            collectionCheck: true,
            defaultCapacity: capacity,
            maxSize: Mathf.Max(1, maxPoolSize)
        );

        PrewarmPool(capacity);
    }

    private void PrewarmPool(int count) {
        PipeMovement[] prewarmedPipes =
            new PipeMovement[count];

        for (int i = 0; i < count; i++) {
            prewarmedPipes[i] = pipePool.Get();
        }

        for (int i = 0; i < count; i++) {
            pipePool.Release(prewarmedPipes[i]);
        }
    }

    private PipeMovement CreatePipe() {
        PipeMovement pipe = Instantiate(
            pipePrefab,
            transform
        );

        pipe.Deactivate();

        return pipe;
    }

    private static void ReturnPipe(PipeMovement pipe) {
        pipe.Deactivate();
    }

    private static void DestroyPipe(PipeMovement pipe) {
        if (pipe != null) {
            Destroy(pipe.gameObject);
        }
    }

    private void SpawnPipePair(
        float heightOffset,
        float spawnX) {
        Vector3 spawnPosition = new Vector3(
            spawnX,
            transform.position.y + heightOffset,
            transform.position.z
        );

        PipeMovement pipe = pipePool.Get();

        pipe.PrepareForSpawn(
            spawnPosition,
            currentGapSize,
            currentMoveSpeed
        );

        activePipes.Add(pipe);

        lastSpawnedPipe = pipe;
        previousHeightOffset = heightOffset;
    }

    private void ReleaseOffscreenPipes() {
        float despawnPosition = DespawnX;

        for (int i = activePipes.Count - 1; i >= 0; i--) {
            PipeMovement pipe = activePipes[i];

            if (pipe.PositionX > despawnPosition)
                continue;

            if (pipe == lastSpawnedPipe) {
                lastSpawnedPipe = null;
            }

            activePipes.RemoveAt(i);

            pipePool.Release(pipe);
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

    public void StartSpawning() {
        if (enabled)
            return;

        if (pipePool == null ||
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

        foreach (PipeMovement pipe in activePipes) {
            pipe.SetMoveSpeed(0f);
        }
    }

    public void UpdateDifficulty(int score) {
        if (!enabled)
            return;

        int newLevel = Mathf.Clamp(
            score / Mathf.Max(1, pointsPerLevel),
            0,
            Mathf.Max(1, maxDifficultyLevel)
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
            (float)level / Mathf.Max(1, maxDifficultyLevel);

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

        currentPipeSpacing = Mathf.Max(
            2.2f,
            Mathf.Lerp(
                pipeSpacing,
                minimumPipeSpacing,
                progress
            )
        );

        currentHeightDifference = Mathf.Lerp(
            maxHeightDifference,
            advancedHeightDifference,
            progress
        );
    }

    private void UpdateActivePipeSpeeds() {
        foreach (PipeMovement pipe in activePipes) {
            pipe.SetMoveSpeed(currentMoveSpeed);
        }
    }
}
