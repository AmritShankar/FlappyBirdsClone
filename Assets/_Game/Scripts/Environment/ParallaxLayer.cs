
using System.Collections.Generic;
using UnityEngine;

public class ParallaxLayer : MonoBehaviour {
    [Header("References")]
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private PipeSpawner pipeSpawner;

    [SerializeField]
    private ResponsiveCamera responsiveCamera;

    [SerializeField]
    private SpriteRenderer tileA;

    [SerializeField]
    private SpriteRenderer tileB;

    [Header("Scroll Settings")]
    [SerializeField, Range(0f, 1f)]
    private float speedMultiplier = 0.2f;

    private readonly List<SpriteRenderer> tiles =
        new List<SpriteRenderer>();

    private Vector3 originalPosition;

    private float tileWidth;
    private float originalLeftEdge;
    private float scrollOffset;

    private float previousLeftEdge;
    private float previousRightEdge;

    private bool layoutInitialized;

    private void Awake() {
        if (!HasRequiredReferences()) {
            Debug.LogError(
                "ParallaxLayer configuration is invalid.",
                this
            );

            enabled = false;
            return;
        }

        originalPosition = tileA.transform.position;

        tileWidth = tileA.bounds.size.x;

        if (tileWidth <= 0f) {
            Debug.LogError(
                "Parallax tile width must be positive.",
                this
            );

            enabled = false;
            return;
        }

        originalLeftEdge =
            originalPosition.x - tileWidth * 0.5f;

        tiles.Add(tileA);
        tiles.Add(tileB);
    }

    private void LateUpdate() {
        if (responsiveCamera.VisibleWidth <= 0f)
            return;

        bool isPlaying =
            gameManager.State == GameState.Playing;

        float leftEdge = responsiveCamera.LeftEdge;
        float rightEdge = responsiveCamera.RightEdge;

        bool layoutChanged =
            !layoutInitialized ||
            !Mathf.Approximately(
                leftEdge, previousLeftEdge) ||
            !Mathf.Approximately(
                rightEdge, previousRightEdge);

        if (!isPlaying && !layoutChanged)
            return;

        if (isPlaying) {
            float scrollSpeed =
                pipeSpawner.CurrentMoveSpeed *
                speedMultiplier;

            scrollOffset = Mathf.Repeat(
                scrollOffset +
                scrollSpeed * Time.deltaTime,
                tileWidth
            );
        }

        if (layoutChanged) {
            UpdateTileCount();

            previousLeftEdge = leftEdge;
            previousRightEdge = rightEdge;
            layoutInitialized = true;
        }

        UpdateTilePositions();
    }

    private void UpdateTileCount() {
        int requiredTiles = Mathf.CeilToInt(
            responsiveCamera.VisibleWidth / tileWidth
        ) + 1;

        while (tiles.Count < requiredTiles) {
            SpriteRenderer newTile = Instantiate(
                tileA,
                transform
            );

            newTile.name = $"Tile_{tiles.Count + 1}";

            tiles.Add(newTile);
        }

        for (int i = 0; i < tiles.Count; i++) {
            tiles[i].gameObject.SetActive(
                i < requiredTiles
            );
        }
    }

    private void UpdateTilePositions() {
        float leftEdge = responsiveCamera.LeftEdge;

        float offsetFromTileEdge = Mathf.Repeat(
            leftEdge - originalLeftEdge + scrollOffset,
            tileWidth
        );

        float firstTileCenter =
            leftEdge - offsetFromTileEdge +
            tileWidth * 0.5f;

        for (int i = 0; i < tiles.Count; i++) {
            if (!tiles[i].gameObject.activeSelf)
                continue;

            Vector3 position = originalPosition;

            position.x =
                firstTileCenter + i * tileWidth;

            tiles[i].transform.position = position;
        }
    }

    private bool HasRequiredReferences() {
        return gameManager != null &&
               pipeSpawner != null &&
               responsiveCamera != null &&
               tileA != null &&
               tileB != null &&
               tileA != tileB &&
               tileA.sprite != null &&
               tileB.sprite == tileA.sprite;
    }
}
