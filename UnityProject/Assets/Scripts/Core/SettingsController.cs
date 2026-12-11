using UnityEngine;
using UnityEngine.UI;

public sealed class SettingsController : MonoBehaviour
{
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider lookSensitivitySlider;
    [SerializeField] private Dropdown qualityDropdown;

    private const string VolumeKey = "settings.volume";
    private const string SensitivityKey = "settings.lookSensitivity";
    private const string QualityKey = "settings.quality";

    public float LookSensitivity { get; private set; } = 1f;

    private void Start()
    {
        LoadSettings();
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        if (lookSensitivitySlider != null)
            lookSensitivitySlider.onValueChanged.AddListener(SetLookSensitivity);
        if (qualityDropdown != null)
            qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    public void LoadSettings()
    {
        float volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        float sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);
        int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());

        if (masterVolumeSlider != null)
            masterVolumeSlider.SetValueWithoutNotify(volume);
        if (lookSensitivitySlider != null)
            lookSensitivitySlider.SetValueWithoutNotify(sensitivity);
        if (qualityDropdown != null)
            qualityDropdown.SetValueWithoutNotify(Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1));

        SetMasterVolume(volume);
        SetLookSensitivity(sensitivity);
        SetQuality(quality);
    }

    public void SetMasterVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
    }

    public void SetLookSensitivity(float value)
    {
        LookSensitivity = Mathf.Clamp(value, 0.2f, 3f);
        PlayerPrefs.SetFloat(SensitivityKey, LookSensitivity);

        PlayerMotor motor = FindFirstObjectByType<PlayerMotor>();
        if (motor != null)
            motor.SetTouchLookSensitivity(LookSensitivity);
    }

    public void SetQuality(int index)
    {
        int safeIndex = Mathf.Clamp(index, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(safeIndex, true);
        PlayerPrefs.SetInt(QualityKey, safeIndex);
    }

    public void SetLowQuality() => SetQuality(0);
    public void SetMediumQuality() => SetQuality(1);
    public void SetHighQuality() => SetQuality(2);

    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (lookSensitivitySlider != null)
            lookSensitivitySlider.onValueChanged.RemoveListener(SetLookSensitivity);
        if (qualityDropdown != null)
            qualityDropdown.onValueChanged.RemoveListener(SetQuality);
        PlayerPrefs.Save();
    }
}
