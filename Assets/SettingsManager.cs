using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("References")]
    public FPSCameraLook cameraLook;
    public AudioSource backgroundMusic;

    [Header("UI")]
    public Slider volumeSlider;
    public Slider mouseSlider;

    private void Start()
    {
        // Load saved settings
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        float sensitivity = PlayerPrefs.GetFloat("Sensitivity", 0.2f);

        // Apply settings
        if (backgroundMusic != null)
            backgroundMusic.volume = volume;

        if (cameraLook != null)
            cameraLook.mouseSensitivity = sensitivity;

        // Setup sliders
        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.wholeNumbers = false;
            volumeSlider.value = volume;

            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (mouseSlider != null)
        {
            mouseSlider.minValue = 0.05f;
            mouseSlider.maxValue = 2f;
            mouseSlider.wholeNumbers = false;
            mouseSlider.value = sensitivity;

            mouseSlider.onValueChanged.RemoveAllListeners();
            mouseSlider.onValueChanged.AddListener(SetMouseSensitivity);
        }
    }

    public void SetVolume(float value)
    {
        if (backgroundMusic != null)
            backgroundMusic.volume = value;

        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }

    public void SetMouseSensitivity(float value)
    {
        if (cameraLook != null)
            cameraLook.mouseSensitivity = value;

        PlayerPrefs.SetFloat("Sensitivity", value);
        PlayerPrefs.Save();
    }
}