using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PipeMovement : MonoBehaviour {
    [Header("Pipe Geometry")]
    [SerializeField]
    private BoxCollider2D upperPipe;

    [SerializeField]
    private BoxCollider2D lowerPipe;

    [SerializeField]
    private PipeScoreTrigger scoreTrigger;

    private Rigidbody2D pipeRigidbody;

    public float PositionX => pipeRigidbody.position.x;

    public bool HasRequiredReferences =>
        upperPipe != null &&
        lowerPipe != null &&
        scoreTrigger != null;

    private void Awake() {
        pipeRigidbody = GetComponent<Rigidbody2D>();
    }

    public void PrepareForSpawn(
        Vector3 spawnPosition,
        float gapSize,
        float moveSpeed) {
        transform.SetPositionAndRotation(
            spawnPosition,
            Quaternion.identity
        );

        SetGapSize(gapSize);

        scoreTrigger.ResetScore();

        gameObject.SetActive(true);

        pipeRigidbody.position = (Vector2)spawnPosition;
        pipeRigidbody.rotation = 0f;
        pipeRigidbody.angularVelocity = 0f;

        SetMoveSpeed(moveSpeed);
    }

    public void SetMoveSpeed(float moveSpeed) {
        pipeRigidbody.linearVelocity =
            Vector2.left * moveSpeed;
    }

    public void Deactivate() {
        pipeRigidbody.linearVelocity = Vector2.zero;
        pipeRigidbody.angularVelocity = 0f;

        gameObject.SetActive(false);
    }

    private void SetGapSize(float gapSize) {
        float halfGap = gapSize * 0.5f;

        float upperY =
            halfGap + upperPipe.size.y * 0.5f;

        float lowerY =
            -halfGap - lowerPipe.size.y * 0.5f;

        SetLocalY(upperPipe.transform, upperY);
        SetLocalY(lowerPipe.transform, lowerY);
    }

    private static void SetLocalY(
        Transform target,
        float positionY) {
        Vector3 position = target.localPosition;

        position.y = positionY;

        target.localPosition = position;
    }
}
