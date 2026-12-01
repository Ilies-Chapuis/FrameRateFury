using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    public const string VolumeKey = "volume";
    public const string DebugKey = "showDebug";

    [SerializeField] private Slider volumeSlider;   // facultatif
    [SerializeField] private Toggle debugToggle;

    void OnEnable()
    {
        debugToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(DebugKey, 1) == 1);
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumeKey, 1f));
    }

    public void OnDebugChanged(bool on)
    {
        PlayerPrefs.SetInt(DebugKey, on ? 1 : 0);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }
}