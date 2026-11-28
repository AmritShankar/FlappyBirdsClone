
using UnityEngine;

public static class BestScoreStorage {
    private const string BestScoreKey = "BestScore";

    public static int Load() {
        return PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    public static void Save(int bestScore) {
        PlayerPrefs.SetInt(BestScoreKey, bestScore);
        PlayerPrefs.Save();
    }
}
