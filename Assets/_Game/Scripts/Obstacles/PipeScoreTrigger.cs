
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PipeScoreTrigger : MonoBehaviour {
    private bool hasAwardedScore;

    public bool TryAwardScore() {
        if (hasAwardedScore)
            return false;

        hasAwardedScore = true;

        return true;
    }

    public void ResetScore() {
        hasAwardedScore = false;
    }
}
