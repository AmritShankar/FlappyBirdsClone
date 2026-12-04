
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour {
    [Header("Flight Settings")]
    [SerializeField, Min(0.1f)]
    private float flapSpeed = 7f;

    [SerializeField, Min(0.1f)]
    private float maxFallSpeed = 10f;
    private Rigidbody2D birdRigidbody;
    private InputAction flapAction;
    private bool flapRequested;

    public event Action FlapPressed;
    public event Action CollisionDetected;
    public event Action PipePassed;
    public event Action FlapPerformed;
    public event Action FlightStopped;
    private int lastFlapInputFrame = -1;

    private void Awake() {
        birdRigidbody = GetComponent<Rigidbody2D>();

        // Keep the bird stationary until gameplay begins.
        birdRigidbody.simulated = false;

        flapAction = new InputAction( 
            "Flap",
            InputActionType.PassThrough
        );

        flapAction.AddBinding("<Keyboard>/space");
        flapAction.AddBinding("<Mouse>/leftButton");
        flapAction.AddBinding("<Touchscreen>/primaryTouch/press");
        flapAction.AddBinding("<Gamepad>/buttonSouth");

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

    private void OnFlapPerformed(
    InputAction.CallbackContext context) {
        if (context.ReadValue<float>() < 0.5f)
            return;

        if (lastFlapInputFrame == Time.frameCount)
            return;

        lastFlapInputFrame = Time.frameCount;

        FlapPressed?.Invoke();
    }

    private void FixedUpdate() {
        if (flapRequested) {
            // Reset velocity to keep every flap consistent.
            birdRigidbody.linearVelocity = Vector2.up * flapSpeed;

            flapRequested = false;

            FlapPerformed?.Invoke();

            return;
        }

        Vector2 velocity = birdRigidbody.linearVelocity;

        if (velocity.y < -maxFallSpeed) {
            velocity.y = -maxFallSpeed;
            birdRigidbody.linearVelocity = velocity;
        }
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

        FlightStopped?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.TryGetComponent(out PipeScoreTrigger scoreTrigger)
            && scoreTrigger.TryAwardScore()) {
            PipePassed?.Invoke();
        }
    }

    private void OnApplicationFocus(bool hasFocus) {
        if (!hasFocus) {
            flapRequested = false;
        }
    }
}
