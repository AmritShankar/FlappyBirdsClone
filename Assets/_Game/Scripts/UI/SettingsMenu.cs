
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour {
    [Header("Gameplay References")]
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private AudioFeedback audioFeedback;

    [Header("Panels")]
    [SerializeField]
    private GameObject mainMenuPanel;

    [SerializeField]
    private GameObject settingsPanel;

    [Header("Volume Controls")]
    [SerializeField]
    private Slider musicSlider;

    [SerializeField]
    private Slider sfxSlider;

    [SerializeField]
    private TMP_Text musicValueText;

    [SerializeField]
    private TMP_Text sfxValueText;

    private void Awake() {
        if (!HasRequiredReferences()) {
            Debug.LogError(
                "SettingsMenu references are missing.",
                this
            );

            enabled = false;
            return;
        }

        settingsPanel.SetActive(false);
    }

    private void OnEnable() {
        musicSlider.onValueChanged.AddListener(
            HandleMusicVolumeChanged
        );

        sfxSlider.onValueChanged.AddListener(
            HandleSfxVolumeChanged
        );
    }

    private void OnDisable() {
        if (musicSlider != null) {
            musicSlider.onValueChanged.RemoveListener(
                HandleMusicVolumeChanged
            );
        }

        if (sfxSlider != null) {
            sfxSlider.onValueChanged.RemoveListener(
                HandleSfxVolumeChanged
            );
        }
    }

    public void OpenSettings() {
        if (!isActiveAndEnabled ||
            !audioFeedback.isActiveAndEnabled ||
            gameManager.State != GameState.Menu ||
            settingsPanel.activeSelf) {
            return;
        }

        RefreshVolumeControls();

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);

        audioFeedback.SetMusicPreview(true);
    }

    public void CloseSettings() {
        if (!IsSettingsOpen())
            return;

        audioFeedback.SaveVolumeSettings();
        audioFeedback.SetMusicPreview(false);

        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void TestSound() {
        if (!IsSettingsOpen())
            return;

        audioFeedback.PlaySfxPreview();
    }

    public void ResetSettings() {
        if (!IsSettingsOpen())
            return;

        audioFeedback.ResetVolumeSettings();

        RefreshVolumeControls();
    }

    private void HandleMusicVolumeChanged(float volume) {
        if (!IsSettingsOpen())
            return;

        audioFeedback.SetMusicVolume(volume);

        UpdateVolumeText(musicValueText, volume);
    }

    private void HandleSfxVolumeChanged(float volume) {
        if (!IsSettingsOpen())
            return;

        audioFeedback.SetSfxVolume(volume);

        UpdateVolumeText(sfxValueText, volume);
    }

    private void RefreshVolumeControls() {
        float musicVolume = audioFeedback.MusicVolume;
        float sfxVolume = audioFeedback.SfxVolume;

        musicSlider.SetValueWithoutNotify(musicVolume);
        sfxSlider.SetValueWithoutNotify(sfxVolume);

        UpdateVolumeText(musicValueText, musicVolume);
        UpdateVolumeText(sfxValueText, sfxVolume);
    }

    private static void UpdateVolumeText(
        TMP_Text valueText,
        float volume) {
        int percentage = Mathf.RoundToInt(volume * 100f);

        valueText.text = $"{percentage}%";
    }

    private bool IsSettingsOpen() {
        return isActiveAndEnabled &&
               audioFeedback.isActiveAndEnabled &&
               gameManager.State == GameState.Menu &&
               settingsPanel.activeSelf;
    }

    private bool HasRequiredReferences() {
        return gameManager != null &&
               audioFeedback != null &&
               mainMenuPanel != null &&
               settingsPanel != null &&
               musicSlider != null &&
               sfxSlider != null &&
               musicValueText != null &&
               sfxValueText != null;
    }
}
