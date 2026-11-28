
using UnityEngine;

public class PipeSpawner : MonoBehaviour {
    [SerializeField]
    private PipeMovement pipePrefab;

    [SerializeField, Min(0.1f)]
    private float spawnInterval = 2f;

    [SerializeField, Min(0f)]
    private float verticalSpawnRange = 1.5f;

    private float timeUntilNextSpawn;

    private void Awake() {
        enabled = false;
    }

    private void Update() {
        timeUntilNextSpawn -= Time.deltaTime;

        if (timeUntilNextSpawn > 0f)
            return;

        SpawnPipePair();
        timeUntilNextSpawn = spawnInterval;
    }

    private void SpawnPipePair() {
        Vector3 spawnPosition = transform.position;

        spawnPosition.y += Random.Range(
            -verticalSpawnRange,
            verticalSpawnRange
        );

        Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity,
            transform
        );
    }

    public void StartSpawning() {
        if (pipePrefab == null) {
            Debug.LogError("Pipe prefab is not assigned.", this);
            return;
        }

        timeUntilNextSpawn = 0f;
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
