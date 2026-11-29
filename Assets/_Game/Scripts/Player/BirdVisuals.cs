
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdVisuals : MonoBehaviour {
    [SerializeField]
    private Transform visual;

    [Header("Flight Rotation")]
    [SerializeField, Range(0f, 90f)]
    private float maxUpwardAngle = 25f;

    [SerializeField, Range(0f, 90f)]
    private float maxDownwardAngle = 70f;

    [SerializeField, Min(0.1f)]
    private float tiltSensitivity = 8f;

    [SerializeField, Min(1f)]
    private float rotationSpeed = 360f;

    [SerializeField]
    private ScalePulse flapPulse;
    private BirdController birdController;
    private Rigidbody2D birdRigidbody;
    private float currentAngle;

    [SerializeField]
    private Animator wingAnimator;

    private void Awake() {
        birdRigidbody = GetComponent<Rigidbody2D>();
        birdController = GetComponent<BirdController>();

        if (visual == null ||
            flapPulse == null ||
            birdController == null ||
            wingAnimator == null) {
            Debug.LogError("BirdVisuals references are missing.", this);
            enabled = false;
        }
    }

    private void LateUpdate() {
        if (!birdRigidbody.simulated)
            return;

        UpdateFlightRotation();
    }

    private void UpdateFlightRotation() {
        float verticalSpeed = birdRigidbody.linearVelocity.y;

        float targetAngle = Mathf.Clamp(
            verticalSpeed * tiltSensitivity,
            -maxDownwardAngle,
            maxUpwardAngle
        );

        currentAngle = Mathf.MoveTowards(
            currentAngle,
            targetAngle,
            rotationSpeed * Time.deltaTime
        );

        visual.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
    }

    private void OnEnable() {
        birdController.FlapPerformed += flapPulse.Play;
        birdController.FlightStopped += FreezeWingAnimation;
    }

    private void OnDisable() {
        if (birdController != null) {
            if (flapPulse != null)
                birdController.FlapPerformed -= flapPulse.Play;

            birdController.FlightStopped -= FreezeWingAnimation;
        }
    }

    private void FreezeWingAnimation() {
        wingAnimator.speed = 0f;
    }
}
