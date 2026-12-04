
using UnityEngine;
using Screen = UnityEngine.Device.Screen;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaLayout : MonoBehaviour {
    private RectTransform rectTransform;

    private Rect previousSafeArea;

    private int previousWidth = -1;
    private int previousHeight = -1;

    private void Awake() {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable() {
        ApplySafeArea();
    }

    private void Update() {
        if (Screen.safeArea == previousSafeArea &&
            Screen.width == previousWidth &&
            Screen.height == previousHeight) {
            return;
        }

        ApplySafeArea();
    }

    private void ApplySafeArea() {
        int width = Screen.width;
        int height = Screen.height;

        if (width <= 0 || height <= 0)
            return;

        Rect safeArea = Screen.safeArea;

        if (safeArea.width <= 0f ||
            safeArea.height <= 0f) {
            return;
        }

        Vector2 anchorMin = new Vector2(
            safeArea.xMin / width,
            safeArea.yMin / height
        );

        Vector2 anchorMax = new Vector2(
            safeArea.xMax / width,
            safeArea.yMax / height
        );

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        previousSafeArea = safeArea;
        previousWidth = width;
        previousHeight = height;
    }
}
