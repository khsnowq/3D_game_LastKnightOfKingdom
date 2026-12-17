using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSettingRow : MonoBehaviour
{
    [SerializeField] private AudioCategory category;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle enabledToggle;
    [SerializeField] private TMP_Text percentText;
    private AudioManager manager;
    private void OnEnable()
    {
        manager = AudioManager.GetOrCreate();
        Refresh();
        if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(ChangeVolume);
        if (enabledToggle != null) enabledToggle.onValueChanged.AddListener(ChangeEnabled);
    }
    private void OnDisable()
    {
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(ChangeVolume);
        if (enabledToggle != null) enabledToggle.onValueChanged.RemoveListener(ChangeEnabled);
        PlayerPrefs.Save();
    }
    public void Refresh()
    {
        if (manager == null) return;
        float value = manager.GetVolume(category); bool active = manager.IsEnabled(category);
        if (volumeSlider != null) { volumeSlider.SetValueWithoutNotify(value); volumeSlider.interactable = active; }
        if (enabledToggle != null) enabledToggle.SetIsOnWithoutNotify(active);
        if (percentText != null) percentText.text = Mathf.RoundToInt((active ? value : 0) * 100) + "%";
    }
    private void ChangeVolume(float value) { if (manager == null) return; manager.SetVolume(category, value); Refresh(); }
    private void ChangeEnabled(bool value) { if (manager == null) return; manager.SetEnabled(category, value); Refresh(); }
}
