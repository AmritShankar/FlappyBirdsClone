
using UnityEngine;

public class AudioFeedback : MonoBehaviour {
    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SfxVolume";

    private const float DefaultMusicVolume = 0.35f;
    private const float DefaultSfxVolume = 0.7f;

    [Header("Gameplay References")]
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private BirdController birdController;

    [Header("Audio Sources")]
    [SerializeField]
    private AudioSource musicSource;

    [SerializeField]
    private AudioSource sfxSource;

    [Header("Sound Effects")]
    [SerializeField]
    private AudioClip flapClip;

    [SerializeField]
    private AudioClip scoreClip;

    [SerializeField]
    private AudioClip impactClip;

    [SerializeField]
    private AudioClip newRecordClip;

    [SerializeField]
    private AudioClip uiClickClip;

    public float MusicVolume => musicSource.volume;
    public float SfxVolume => sfxSource.volume;

    private void Awake() {
        if (!HasRequiredReferences()) {
            Debug.LogError(
                "AudioFeedback references are missing.",
                this
            );

            enabled = false;
            return;
        }

        LoadVolumeSettings();
    }

    private void OnEnable() {
        birdController.FlapPerformed += PlayFlapSound;
        gameManager.ScoreChanged += PlayScoreSound;
        gameManager.StateChanged += HandleStateChanged;

        UpdateMusic(gameManager.State);
    }

    private void OnDisable() {
        if (birdController != null) {
            birdController.FlapPerformed -= PlayFlapSound;
        }

        if (gameManager != null) {
            gameManager.ScoreChanged -= PlayScoreSound;
            gameManager.StateChanged -= HandleStateChanged;
        }

        if (musicSource != null)
            musicSource.Stop();

        if (sfxSource != null)
            sfxSource.Stop();
    }

    private void PlayFlapSound() {
        sfxSource.PlayOneShot(flapClip, 0.65f);
    }

    private void PlayScoreSound(int score) {
        sfxSource.PlayOneShot(scoreClip, 0.8f);
    }

    private void HandleStateChanged(GameState state) {
        UpdateMusic(state);

        if (state == GameState.GameOver) {
            AudioClip resultClip = gameManager.IsNewBestScore
                ? newRecordClip
                : impactClip;

            sfxSource.PlayOneShot(resultClip);
        }
    }

    private void UpdateMusic(GameState state) {
        if (state == GameState.Playing) {
            if (!musicSource.isPlaying)
                musicSource.Play();
        } else {
            musicSource.Stop();
        }
    }

    private void LoadVolumeSettings() {
        musicSource.volume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(
                MusicVolumeKey,
                DefaultMusicVolume
            )
        );

        sfxSource.volume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(
                SfxVolumeKey,
                DefaultSfxVolume
            )
        );
    }

    public void SetMusicVolume(float volume) {
        musicSource.volume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(
            MusicVolumeKey,
            musicSource.volume
        );
    }

    public void SetSfxVolume(float volume) {
        sfxSource.volume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(
            SfxVolumeKey,
            sfxSource.volume
        );
    }

    public void SaveVolumeSettings() {
        PlayerPrefs.Save();
    }


    public void SetMusicPreview(bool play) {
        if (!isActiveAndEnabled ||
            gameManager.State != GameState.Menu) {
            return;
        }

        if (play) {
            if (!musicSource.isPlaying) {
                musicSource.Play();
            }
        } else {
            musicSource.Stop();
        }
    }

    public void PlaySfxPreview() {
        if (!isActiveAndEnabled ||
            gameManager.State != GameState.Menu) {
            return;
        }

        sfxSource.PlayOneShot(scoreClip, 0.8f);
    }

    public void ResetVolumeSettings() {
        SetMusicVolume(DefaultMusicVolume);
        SetSfxVolume(DefaultSfxVolume);
    }


    private bool HasRequiredReferences() {
        return gameManager != null &&
               birdController != null &&
               musicSource != null &&
               musicSource.clip != null &&
               sfxSource != null &&
               musicSource != sfxSource &&
               flapClip != null &&
               scoreClip != null &&
               impactClip != null &&
               newRecordClip != null;
    }

    public void PlayUiClick() {
        if (!isActiveAndEnabled || uiClickClip == null)
            return;

        sfxSource.PlayOneShot(uiClickClip, 0.5f);
    }
}
