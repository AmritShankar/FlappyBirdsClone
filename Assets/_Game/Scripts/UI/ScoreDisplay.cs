
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreDisplay : MonoBehaviour {
    [SerializeField]
    private GameManager gameManager;

    private TextMeshProUGUI scoreText;

    private void Awake() {
        scoreText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable() {
        if (gameManager == null) {
            Debug.LogError("GameManager is not assigned.", this);
            enabled = false;
            return;
        }

        gameManager.ScoreChanged += UpdateScoreDisplay;

        UpdateScoreDisplay(gameManager.Score);
    }

    private void OnDisable() {
        if (gameManager != null) {
            gameManager.ScoreChanged -= UpdateScoreDisplay;
        }
    }

    private void UpdateScoreDisplay(int score) {
        scoreText.text = score.ToString();
    }
}
