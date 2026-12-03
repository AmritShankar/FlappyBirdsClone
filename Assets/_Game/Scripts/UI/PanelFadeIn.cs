
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PanelFadeIn : MonoBehaviour {
    [SerializeField, Min(0.01f)]
    private float duration = 0.18f;

    private CanvasGroup canvasGroup;
    private Coroutine fadeRoutine;

    private void Awake() {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable() {
        fadeRoutine = StartCoroutine(FadeIn());
    }

    private void OnDisable() {
        if (fadeRoutine != null) {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
    }

    private IEnumerator FadeIn() {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        float elapsedTime = 0f;

        while (elapsedTime < duration) {
            yield return null;

            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / duration
            );

            canvasGroup.alpha = Mathf.SmoothStep(
                0f,
                1f,
                progress
            );
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;

        fadeRoutine = null;
    }
}
