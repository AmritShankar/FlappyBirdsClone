
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI), typeof(ScalePulse))]
public class ScoreDisplay : MonoBehaviour {
    [SerializeField]
    private GameManager gameManager;

    private TextMeshProUGUI scoreText;
    private ScalePulse scorePulse;

    private void Awake() {
        scoreText = GetComponent<TextMeshProUGUI>();
        scorePulse = GetComponent<ScalePulse>();
    }

    private void OnEnable() {
        if (gameManager == null || scorePulse == null) {
            Debug.LogError("ScoreDisplay references are missing.", this);
            enabled = false;
            return;
        }

        gameManager.ScoreChanged += HandleScoreChanged;

        UpdateScoreDisplay(gameManager.Score);
    }

    private void OnDisable() {
        if (gameManager != null) {
            gameManager.ScoreChanged -= HandleScoreChanged;
        }
    }

    private void HandleScoreChanged(int score) {
        UpdateScoreDisplay(score);

        scorePulse.Play();
    }

    private void UpdateScoreDisplay(int score) {
        scoreText.text = score.ToString();
    }
}
