using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent, RequireComponent(typeof(Button))]
public class UIButtonAudio : MonoBehaviour
{
    private Button button;
    private void Awake() { button = GetComponent<Button>(); button.onClick.AddListener(Play); }
    private void OnDestroy() { if (button != null) button.onClick.RemoveListener(Play); }
    private void Play() { AudioManager.Instance?.PlayUI(UIAudioCue.Click); }
}
