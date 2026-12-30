using UnityEngine;
using UnityEngine.UI;  
using UnityEngine.Audio;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider qualitySlider;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private TextMeshProUGUI volumeText;
    [SerializeField] private TextMeshProUGUI qualityText;

    public void OnEnable()
    {
        RefreshSettings();
    }
    private void Update()
    {
        volumeText.text = $"Volume: {(int)(volumeSlider.value * 100)}%";
        qualityText.text = $"Quality: {QualitySettings.names[(int)qualitySlider.value]}";
    }

    public void RefreshSettings()
    {
         // Set sliders to current settings
        volumeSlider.value = GameData.VolumeLevel;
        qualitySlider.value = GameData.QualityLevel;

        Apply();
    }

    public void Apply()
    {
        GameData.QualityLevel = (int)qualitySlider.value;
        GameData.VolumeLevel = volumeSlider.value;

        QualitySettings.SetQualityLevel(GameData.QualityLevel);
        audioMixer.SetFloat("Volume", Mathf.Log10(GameData.VolumeLevel) * 20);
    }
    public void TempApply()
    {
        audioMixer.SetFloat("Volume", Mathf.Log10(volumeSlider.value) * 20); // Apply volume immediately for preview
    }
}