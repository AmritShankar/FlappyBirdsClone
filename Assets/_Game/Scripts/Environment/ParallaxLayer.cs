
using UnityEngine;

public class ParallaxLayer : MonoBehaviour {
    [Header("References")]
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private PipeSpawner pipeSpawner;

    [SerializeField]
    private SpriteRenderer tileA;

    [SerializeField]
    private SpriteRenderer tileB;

    [Header("Scroll Settings")]
    [SerializeField, Range(0f, 1f)]
    private float speedMultiplier = 0.2f;

    private Vector3 startPosition;
    private float tileWidth;
    private float scrollOffset;

    private void Awake() {
        if (gameManager == null ||
            pipeSpawner == null ||
            tileA == null ||
            tileB == null ||
            tileA.sprite == null ||
            tileB.sprite != tileA.sprite) {
            Debug.LogError("ParallaxLayer references are invalid.", this);
            enabled = false;
            return;
        }

        startPosition = tileA.transform.localPosition;
        tileWidth = tileA.sprite.bounds.size.x;

        UpdateTilePositions();
    }

    private void LateUpdate() {
        if (gameManager.State != GameState.Playing)
            return;

        float scrollSpeed =
            pipeSpawner.CurrentMoveSpeed * speedMultiplier;

        scrollOffset = Mathf.Repeat(
            scrollOffset + scrollSpeed * Time.deltaTime,
            tileWidth
        );

        UpdateTilePositions();
    }

    private void UpdateTilePositions() {
        Vector3 position = startPosition;
        position.x -= scrollOffset;

        tileA.transform.localPosition = position;

        position.x += tileWidth;

        tileB.transform.localPosition = position;
    }
}
