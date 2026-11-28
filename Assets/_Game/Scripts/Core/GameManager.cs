using System;
using UnityEngine;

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

    public event Action<int> ScoreChanged;

    private void IncreaseScore() {
        if (State != GameState.Playing)
            return;

        Score++;

        ScoreChanged?.Invoke(Score);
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
    }

    private void EndGame() {
        if (State != GameState.Playing)
            return;

        State = GameState.GameOver;

        birdController.StopFlight();
        pipeSpawner.StopSpawning();
    }
}
