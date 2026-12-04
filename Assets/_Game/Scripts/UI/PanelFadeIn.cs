
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class PanelFadeIn : MonoBehaviour {
    [SerializeField, Min(0.01f)]
    private float duration = 0.18f;

    private CanvasGroup canvasGroup;
    private Coroutine fadeRoutine;

    [SerializeField]
    private Selectable firstSelected;

    private void Awake() {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable() {
        fadeRoutine = StartCoroutine(FadeIn());
    }

    private void OnDisable() {
        if (EventSystem.current != null) {
            GameObject selected =
                EventSystem.current.currentSelectedGameObject;

            if (selected != null &&
                selected.transform.IsChildOf(transform)) {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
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

        if (firstSelected != null &&
            firstSelected.IsActive() &&
            firstSelected.IsInteractable() &&
            EventSystem.current != null) {
            EventSystem.current.SetSelectedGameObject(
                firstSelected.gameObject
            );
        }

        fadeRoutine = null;
    }
}
