
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonFeedback : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler {
    [SerializeField]
    private AudioFeedback audioFeedback;

    [Header("Animation Settings")]
    [SerializeField, Min(1f)]
    private float hoverScale = 1.04f;

    [SerializeField, Range(0.5f, 1f)]
    private float pressedScale = 0.94f;

    [SerializeField, Min(0.1f)]
    private float animationSpeed = 2f;

    private Button button;
    private Vector3 originalScale;
    private float currentScale = 1f;

    private bool isHovered;
    private bool isPressed;

    private void Awake() {
        button = GetComponent<Button>();
        originalScale = transform.localScale;
    }

    private void OnEnable() {
        button.onClick.AddListener(PlayClickSound);
    }

    private void OnDisable() {
        button.onClick.RemoveListener(PlayClickSound);

        isHovered = false;
        isPressed = false;
        currentScale = 1f;

        transform.localScale = originalScale;
    }

    private void Update() {
        float targetScale = GetTargetScale();

        if (Mathf.Approximately(currentScale, targetScale))
            return;

        currentScale = Mathf.MoveTowards(
            currentScale,
            targetScale,
            animationSpeed * Time.unscaledDeltaTime
        );

        transform.localScale = originalScale * currentScale;
    }

    private float GetTargetScale() {
        if (!button.IsInteractable() || !isHovered)
            return 1f;

        return isPressed ? pressedScale : hoverScale;
    }

    public void OnPointerEnter(PointerEventData eventData) {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData) {
        isHovered = false;
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData) {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        isPressed = false;
    }

    private void PlayClickSound() {
        if (audioFeedback != null) {
            audioFeedback.PlayUiClick();
        }
    }
}
