
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PipeMovement : MonoBehaviour {
    [SerializeField, Min(0.1f)]
    private float moveSpeed = 3.5f;

    [SerializeField]
    private float despawnX = -11f;

    private Rigidbody2D pipeRigidbody;

    private void Awake() {
        pipeRigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable() {
        pipeRigidbody.linearVelocity = Vector2.left * moveSpeed;
    }

    private void OnDisable() {
        pipeRigidbody.linearVelocity = Vector2.zero;
    }

    private void FixedUpdate() {
        if (pipeRigidbody.position.x <= despawnX) {
            Destroy(gameObject);
        }
    }
}
