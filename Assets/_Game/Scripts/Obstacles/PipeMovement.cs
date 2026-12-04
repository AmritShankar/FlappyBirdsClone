
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PipeMovement : MonoBehaviour {
    [Header("Pipe Geometry")]
    [SerializeField]
    private BoxCollider2D upperPipe;

    [SerializeField]
    private BoxCollider2D lowerPipe;

    [Header("Movement Settings")]
    [SerializeField, Min(0f)]
    private float despawnPadding = 2.1f;

    private ResponsiveCamera responsiveCamera;

    private Rigidbody2D pipeRigidbody;

    public float PositionX => pipeRigidbody.position.x;

    public bool HasGapReferences =>
        upperPipe != null && lowerPipe != null;

    private void Awake() {
        pipeRigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate() {
        if (responsiveCamera == null)
            return;

        float despawnPosition =
            responsiveCamera.LeftEdge - despawnPadding;

        if (PositionX <= despawnPosition) {
            Destroy(gameObject);
        }
    }

    private void OnDisable() {
        if (pipeRigidbody != null) {
            pipeRigidbody.linearVelocity = Vector2.zero;
        }
    }

    public void SetMoveSpeed(float moveSpeed) {
        pipeRigidbody.linearVelocity =
            Vector2.left * moveSpeed;
    }

    public void SetGapSize(float gapSize) {
        if (!HasGapReferences) {
            Debug.LogError(
                "Pipe collider references are missing.",
                this
            );

            return;
        }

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

    public void SetViewport(ResponsiveCamera viewport) {
        responsiveCamera = viewport;
    }
}
