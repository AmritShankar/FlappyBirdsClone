
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PipeMovement : MonoBehaviour {
    [SerializeField]
    private float despawnX = -11f;

    private Rigidbody2D pipeRigidbody;

    public float PositionX => pipeRigidbody.position.x;

    private void Awake() {
        pipeRigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate() {
        if (PositionX <= despawnX) {
            Destroy(gameObject);
        }
    }

    private void OnDisable() {
        pipeRigidbody.linearVelocity = Vector2.zero;
    }

    public void SetMoveSpeed(float moveSpeed) {
        pipeRigidbody.linearVelocity = Vector2.left * moveSpeed;
    }
}
