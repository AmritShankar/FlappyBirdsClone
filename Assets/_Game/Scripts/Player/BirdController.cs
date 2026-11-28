
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour {
    [SerializeField, Min(0.1f)]
    private float flapSpeed = 7f;

    private Rigidbody2D birdRigidbody;
    private InputAction flapAction;
    private bool flapRequested;

    public event Action FlapPressed;
    public event Action CollisionDetected;

    public event Action PipePassed;

    private void Awake() {
        birdRigidbody = GetComponent<Rigidbody2D>();

        // Keep the bird stationary until gameplay begins.
        birdRigidbody.simulated = false;

        flapAction = new InputAction("Flap", InputActionType.Button);

        flapAction.AddBinding("<Keyboard>/space");
        flapAction.AddBinding("<Mouse>/leftButton");
        flapAction.AddBinding("<Touchscreen>/primaryTouch/press");

        flapAction.performed += OnFlapPerformed;
    }

    private void OnEnable() {
        flapAction.Enable();
    }

    private void OnDisable() {
        flapAction.Disable();
        flapRequested = false;
    }

    private void OnDestroy() {
        flapAction.performed -= OnFlapPerformed;
        flapAction.Dispose();
    }

    private void OnFlapPerformed(InputAction.CallbackContext context) {
        FlapPressed?.Invoke();
    }

    private void FixedUpdate() {
        if (!flapRequested)
            return;

        // Reset velocity to make every flap consistent.
        birdRigidbody.linearVelocity = Vector2.up * flapSpeed;

        flapRequested = false;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        CollisionDetected?.Invoke();
    }

    public void StartFlight() {
        birdRigidbody.simulated = true;
    }

    public void RequestFlap() {
        flapRequested = true;
    }

    public void StopFlight() {
        birdRigidbody.linearVelocity = Vector2.zero;
        birdRigidbody.simulated = false;

        enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.TryGetComponent(out PipeScoreTrigger scoreTrigger)
            && scoreTrigger.TryAwardScore()) {
            PipePassed?.Invoke();
        }
    }
}
