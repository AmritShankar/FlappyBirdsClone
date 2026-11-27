
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdController : MonoBehaviour {
    [SerializeField, Min(0.1f)]
    private float flapSpeed = 7f;

    private Rigidbody2D birdRigidbody;
    private InputAction flapAction;
    private bool flapRequested;

    private void Awake() {
        birdRigidbody = GetComponent<Rigidbody2D>();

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
        flapRequested = true;
    }

    private void FixedUpdate() {
        if (!flapRequested)
            return;

        // Reset vertical velocity for a consistent flap,
        // regardless of the bird's current falling speed.
        birdRigidbody.linearVelocity = Vector2.up * flapSpeed;

        flapRequested = false;
    }
}
