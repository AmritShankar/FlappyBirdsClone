
using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour {
    [SerializeField]
    private GameManager gameManager;

    [Header("Main Menu UI")]
    [SerializeField]
    private GameObject mainMenuPanel;

    [SerializeField]
    private TMP_Text menuBestScoreText;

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
            Debug.LogError(
                "GameUI references are missing.",
                this
            );

            enabled = false;
            return;
        }

        gameManager.StateChanged += UpdateUI;
    }

    private void Start() {
        UpdateUI(gameManager.State);
    }

    private void OnDisable() {
        if (gameManager != null) {
            gameManager.StateChanged -= UpdateUI;
        }
    }

    private void UpdateUI(GameState state) {
        bool isMenu = state == GameState.Menu;
        bool isReady = state == GameState.Ready;
        bool isPlaying = state == GameState.Playing;
        bool isGameOver = state == GameState.GameOver;

        mainMenuPanel.SetActive(isMenu);
        readyText.SetActive(isReady);
        scoreHUD.SetActive(isReady || isPlaying);

        if (isMenu) {
            UpdateMainMenuUI();
        }

        if (isGameOver) {
            UpdateGameOverUI();
        }

        gameOverPanel.SetActive(isGameOver);
    }

    private void UpdateMainMenuUI() {
        menuBestScoreText.text =
            $"Best Score: {gameManager.BestScore}";
    }

    private void UpdateGameOverUI() {
        finalScoreText.text = $"Score: {gameManager.Score}";
        bestScoreText.text = $"Best: {gameManager.BestScore}";

        newRecordText.SetActive(gameManager.IsNewBestScore);
    }

    private bool HasRequiredReferences() {
        return gameManager != null &&
               mainMenuPanel != null &&
               menuBestScoreText != null &&
               readyText != null &&
               scoreHUD != null &&
               gameOverPanel != null &&
               finalScoreText != null &&
               bestScoreText != null &&
               newRecordText != null;
    }
}
