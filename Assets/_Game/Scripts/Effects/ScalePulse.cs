
using UnityEngine;

public class ScalePulse : MonoBehaviour {
    [SerializeField]
    private Vector3 scaleMultiplier = new Vector3(1.2f, 1.2f, 1f);

    [SerializeField, Min(0.01f)]
    private float duration = 0.15f;

    private Vector3 originalScale;
    private Vector3 pulseScale;
    private float elapsedTime;

    private void Awake() {
        originalScale = transform.localScale;
        pulseScale = Vector3.Scale(originalScale, scaleMultiplier);

        enabled = false;
    }

    public void Play() {
        elapsedTime = 0f;
        transform.localScale = pulseScale;

        enabled = true;
    }

    private void Update() {
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= duration) {
            enabled = false;
            return;
        }

        float progress = elapsedTime / duration;
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

        transform.localScale = Vector3.Lerp(
            pulseScale,
            originalScale,
            easedProgress
        );
    }

    private void OnDisable() {
        transform.localScale = originalScale;
    }
}
