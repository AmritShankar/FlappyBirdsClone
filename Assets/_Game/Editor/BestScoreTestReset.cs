
using UnityEditor;

[InitializeOnLoad]
public static class BestScoreTestReset {
    private const bool ResetOnPlay = true;

    static BestScoreTestReset() {
        EditorApplication.playModeStateChanged += HandlePlayModeChange;
    }

    private static void HandlePlayModeChange(PlayModeStateChange state) {
        if (!ResetOnPlay)
            return;

        if (state == PlayModeStateChange.ExitingEditMode) {
            BestScoreStorage.Save(0);
        }
    }
}
