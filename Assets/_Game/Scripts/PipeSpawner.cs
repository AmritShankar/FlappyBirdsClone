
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
        if (pipePrefab == null) {
            Debug.LogError("Pipe prefab is not assigned.", this);
            enabled = false;
        }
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

        Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
    }
}
