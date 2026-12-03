
using System.Collections;
using UnityEngine;

public class GameplayFeedback : MonoBehaviour {
    [Header("References")]
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private PipeSpawner pipeSpawner;

    [SerializeField]
    private GameObject speedNotice;

    [SerializeField]
    private CanvasGroup impactFlash;

    [Header("Feedback Settings")]
    [SerializeField, Min(0.1f)]
    private float noticeDuration = 1f;

    [SerializeField, Min(0.01f)]
    private float flashDuration = 0.18f;

    [SerializeField, Range(0f, 1f)]
    private float flashOpacity = 0.25f;

    private Coroutine speedNoticeRoutine;

    private void OnEnable() {
        if (gameManager == null ||
            pipeSpawner == null ||
            speedNotice == null ||
            impactFlash == null) {
            Debug.LogError("GameplayFeedback references are missing.", this);
            enabled = false;
            return;
        }

        speedNotice.SetActive(false);
        impactFlash.alpha = 0f;

        gameManager.StateChanged += HandleStateChanged;
        pipeSpawner.DifficultyIncreased += ShowSpeedNotice;
    }

    private void OnDisable() {
        if (gameManager != null)
            gameManager.StateChanged -= HandleStateChanged;

        if (pipeSpawner != null)
            pipeSpawner.DifficultyIncreased -= ShowSpeedNotice;

        StopAllCoroutines();
        speedNoticeRoutine = null;

        if (speedNotice != null)
            speedNotice.SetActive(false);

        if (impactFlash != null)
            impactFlash.alpha = 0f;
    }

    private void ShowSpeedNotice() {
        HideSpeedNotice();

        speedNoticeRoutine = StartCoroutine(DisplaySpeedNotice());
    }

    private IEnumerator DisplaySpeedNotice() {
        speedNotice.SetActive(true);

        yield return new WaitForSecondsRealtime(noticeDuration);

        speedNotice.SetActive(false);
        speedNoticeRoutine = null;
    }

    private void HideSpeedNotice() {
        if (speedNoticeRoutine != null) {
            StopCoroutine(speedNoticeRoutine);
            speedNoticeRoutine = null;
        }

        speedNotice.SetActive(false);
    }

    private void HandleStateChanged(GameState state) {
        if (state != GameState.GameOver)
            return;

        HideSpeedNotice();

        StartCoroutine(PlayImpactFlash());
    }

    private IEnumerator PlayImpactFlash() {
        impactFlash.alpha = flashOpacity;

        float elapsedTime = 0f;

        while (elapsedTime < flashDuration) {
            yield return null;

            elapsedTime += Time.unscaledDeltaTime;

            impactFlash.alpha = Mathf.Lerp(
                flashOpacity,
                0f,
                elapsedTime / flashDuration
            );
        }

        impactFlash.alpha = 0f;
    }
}
