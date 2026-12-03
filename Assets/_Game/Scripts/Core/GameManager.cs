
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState {
    Ready,
    Playing,
    GameOver,
    Menu
}

public class GameManager : MonoBehaviour {
    [SerializeField]
    private BirdController birdController;

    [SerializeField]
    private PipeSpawner pipeSpawner;

    public GameState State { get; private set; } = GameState.Menu;

    public int Score { get; private set; }

    public int BestScore { get; private set; }

    public bool IsNewBestScore { get; private set; }

    public event Action<int> ScoreChanged;
    public event Action<GameState> StateChanged;

    private static bool startInReadyState;

    private bool isRestarting;
    private int readyEnteredFrame = -1;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSessionFlags() {
        startInReadyState = false;
    }

    private void Awake() {
        BestScore = BestScoreStorage.Load();

        State = startInReadyState
            ? GameState.Ready
            : GameState.Menu;

        startInReadyState = false;

        if (State == GameState.Ready) {
            readyEnteredFrame = Time.frameCount;
        }
    }

    private void OnEnable() {
        if (birdController == null || pipeSpawner == null) {
            Debug.LogError(
                "GameManager references are missing.",
                this
            );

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

    public void OpenReadyScreen() {
        if (State != GameState.Menu || isRestarting)
            return;

        State = GameState.Ready;
        readyEnteredFrame = Time.frameCount;

        StateChanged?.Invoke(State);
    }

    private void HandleFlapPressed() {
        if (isRestarting)
            return;

        if (State == GameState.Ready) {
            if (Time.frameCount <= readyEnteredFrame)
                return;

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

    private void IncreaseScore() {
        if (State != GameState.Playing)
            return;

        Score++;

        pipeSpawner.UpdateDifficulty(Score);

        ScoreChanged?.Invoke(Score);
    }

    private void UpdateBestScore() {
        if (Score <= BestScore)
            return;

        BestScore = Score;
        IsNewBestScore = true;

        BestScoreStorage.Save(BestScore);
    }

    public void RestartGame() {
        if (State != GameState.GameOver)
            return;

        ReloadScene(true);
    }

    public void ReturnToMenu() {
        if (State != GameState.GameOver)
            return;

        ReloadScene(false);
    }

    private void ReloadScene(bool skipMenu) {
        if (isRestarting)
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
        startInReadyState = skipMenu;

        SceneManager.LoadSceneAsync(sceneIndex);
    }
}
