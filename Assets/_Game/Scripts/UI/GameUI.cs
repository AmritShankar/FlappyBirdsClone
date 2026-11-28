
using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour {
    [SerializeField]
    private GameManager gameManager;

    [Header("Gameplay UI")]
    [SerializeField]
    private GameObject readyText;

    [SerializeField]
    private GameObject scoreHUD;

    [Header("Game Over UI")]
    [SerializeField]
    private GameObject gameOverPanel;

    [SerializeField]
    private TMP_Text finalScoreText;

    [SerializeField]
    private TMP_Text bestScoreText;

    [SerializeField]
    private GameObject newRecordText;

    private void OnEnable() {
        if (!HasRequiredReferences()) {
            Debug.LogError("GameUI references are missing.", this);
            enabled = false;
            return;
        }

        gameManager.StateChanged += UpdateUI;

        UpdateUI(gameManager.State);
    }

    private void OnDisable() {
        if (gameManager != null) {
            gameManager.StateChanged -= UpdateUI;
        }
    }

    private void UpdateUI(GameState state) {
        bool isGameOver = state == GameState.GameOver;

        readyText.SetActive(state == GameState.Ready);
        scoreHUD.SetActive(!isGameOver);

        if (isGameOver) {
            UpdateGameOverUI();
        }

        gameOverPanel.SetActive(isGameOver);
    }

    private void UpdateGameOverUI() {
        finalScoreText.text = $"Score: {gameManager.Score}";
        bestScoreText.text = $"Best: {gameManager.BestScore}";

        newRecordText.SetActive(gameManager.IsNewBestScore);
    }

    private bool HasRequiredReferences() {
        return gameManager != null &&
               readyText != null &&
               scoreHUD != null &&
               gameOverPanel != null &&
               finalScoreText != null &&
               bestScoreText != null &&
               newRecordText != null;
    }
}
