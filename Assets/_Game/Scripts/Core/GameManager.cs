using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState {
    Ready,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour {
    [SerializeField]
    private BirdController birdController;

    [SerializeField]
    private PipeSpawner pipeSpawner;

    public GameState State { get; private set; } = GameState.Ready;

    public int Score { get; private set; }

    public int BestScore { get; private set; }

    public bool IsNewBestScore { get; private set; }

    public event Action<int> ScoreChanged;

    public event Action<GameState> StateChanged;

    private bool isRestarting;

    private void IncreaseScore() {
        if (State != GameState.Playing)
            return;

        Score++;

        pipeSpawner.UpdateDifficulty(Score);

        ScoreChanged?.Invoke(Score);
    }


    private void Awake() {
        BestScore = BestScoreStorage.Load();
    }

    private void OnEnable() {
        if (birdController == null || pipeSpawner == null) {
            Debug.LogError("GameManager references are missing.", this);
            enabled = false;
            return;
        }

        birdController.FlapPressed += HandleFlapPressed;
        birdController.CollisionDetected += EndGame;
        birdController.PipePassed += IncreaseScore;
    }

    private void OnDisable() {
        if (birdController != null) {
            birdController.FlapPressed -= HandleFlapPressed;
            birdController.CollisionDetected -= EndGame;
            birdController.PipePassed -= IncreaseScore;
        }
    }

    private void HandleFlapPressed() {
        if (State == GameState.Ready) {
            StartGame();
        }

        if (State == GameState.Playing) {
            birdController.RequestFlap();
        }
    }

    private void StartGame() {
        State = GameState.Playing;

        birdController.StartFlight();
        pipeSpawner.StartSpawning();

        StateChanged?.Invoke(State);
    }

    private void EndGame() {
        if (State != GameState.Playing)
            return;

        State = GameState.GameOver;

        birdController.StopFlight();
        pipeSpawner.StopSpawning();

        UpdateBestScore();

        StateChanged?.Invoke(State);
    }

    public void RestartGame() {
        if (State != GameState.GameOver || isRestarting)
            return;

        int sceneIndex = gameObject.scene.buildIndex;

        if (sceneIndex < 0) {
            Debug.LogError(
                "Gameplay scene is missing from the build scene list.",
                this
            );

            return;
        }

        isRestarting = true;

        SceneManager.LoadSceneAsync(sceneIndex);
    }

    private void UpdateBestScore() {
        if (Score <= BestScore)
            return;

        BestScore = Score;
        IsNewBestScore = true;

        BestScoreStorage.Save(BestScore);
    }
}
