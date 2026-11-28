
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

    private Rigidbody2D birdRigidbody;
    private float currentAngle;

    private void Awake() {
        birdRigidbody = GetComponent<Rigidbody2D>();

        if (visual == null) {
            Debug.LogError("Bird visual is not assigned.", this);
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
}
