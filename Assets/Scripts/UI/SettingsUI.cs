using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private AudioSettingRow[] rows;
    [SerializeField] private Button resetButton;
    private void OnEnable() { if (resetButton != null) resetButton.onClick.AddListener(ResetDefaults); }
    private void OnDisable() { if (resetButton != null) resetButton.onClick.RemoveListener(ResetDefaults); PlayerPrefs.Save(); }
    public void ResetDefaults()
    {
        var manager = AudioManager.GetOrCreate();
        if (manager == null) return;
        manager.ResetDefaults();
        if (rows != null) foreach (var row in rows) if (row != null) row.Refresh();
    }
}
