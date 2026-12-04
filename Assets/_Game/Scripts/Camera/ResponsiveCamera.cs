
using UnityEngine;
using Screen = UnityEngine.Device.Screen;

[RequireComponent(typeof(Camera))]
public class ResponsiveCamera : MonoBehaviour {
    [Header("Scene References")]
    [SerializeField]
    private Transform bird;

    [SerializeField]
    private Transform ambientEmitter;

    [Header("Camera Settings")]
    [SerializeField, Min(0.1f)]
    private float orthographicSize = 5f;

    [SerializeField, Range(0.1f, 0.5f)]
    private float birdViewportX = 0.275f;

    [SerializeField, Min(0f)]
    private float ambientSpawnPadding = 0.9f;

    private Camera gameCamera;

    private int previousWidth = -1;
    private int previousHeight = -1;

    public float VisibleWidth { get; private set; }

    public float LeftEdge { get; private set; }

    public float RightEdge { get; private set; }

    private void Awake() {
        gameCamera = GetComponent<Camera>();

        if (bird == null || !gameCamera.orthographic) {
            Debug.LogError(
                "ResponsiveCamera configuration is invalid.",
                this
            );

            enabled = false;
            return;
        }

        ApplyLayout();
    }

    private void Update() {
        if (Screen.width == previousWidth &&
            Screen.height == previousHeight) {
            return;
        }

        ApplyLayout();
    }

    private void ApplyLayout() {
        int width = Screen.width;
        int height = Screen.height;

        if (width <= 0 || height <= 0)
            return;

        previousWidth = width;
        previousHeight = height;

        float aspect = (float)width / height;

        gameCamera.rect = new Rect(0f, 0f, 1f, 1f);
        gameCamera.aspect = aspect;
        gameCamera.orthographicSize = orthographicSize;

        VisibleWidth = orthographicSize * 2f * aspect;

        Vector3 cameraPosition = transform.position;

        cameraPosition.x = bird.position.x +
            (0.5f - birdViewportX) * VisibleWidth;

        transform.position = cameraPosition;

        float halfWidth = VisibleWidth * 0.5f;

        LeftEdge = cameraPosition.x - halfWidth;
        RightEdge = cameraPosition.x + halfWidth;

        UpdateAmbientEmitter();
    }

    private void UpdateAmbientEmitter() {
        if (ambientEmitter == null)
            return;

        Vector3 position = ambientEmitter.position;

        position.x = RightEdge + ambientSpawnPadding;

        ambientEmitter.position = position;
    }
}
