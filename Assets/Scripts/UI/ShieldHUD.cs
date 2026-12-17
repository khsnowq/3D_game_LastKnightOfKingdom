using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShieldHUD : MonoBehaviour
{
    [SerializeField] private GameObject shieldRoot;
    [SerializeField] private Image radialFill;
    [SerializeField] private Image shieldIcon;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Color readyColor = new Color32(214, 187, 126, 255);
    [SerializeField] private Color blockingColor = new Color32(255, 220, 145, 255);
    [SerializeField] private Color cooldownColor = new Color32(150, 89, 92, 255);
    [SerializeField] private Color disabledIconColor = new Color32(125, 125, 125, 255);
    private Player player;
    private PlayerBlock block;

    private void LateUpdate()
    {
        if (player != Player.Instance || player == null)
        {
            player = Player.Instance;
            block = player != null ? player.GetComponent<PlayerBlock>() : null;
        }
        bool visible = player != null && player.IsAlive() && block != null && LevelManager.Instance != null;
        if (shieldRoot != null && shieldRoot != gameObject && shieldRoot.activeSelf != visible)
            shieldRoot.SetActive(visible);
        if (!visible) return;

        float fill = 1f;
        string timer = "";
        string status = "READY";
        Color color = readyColor;
        bool dim = false;
        if (block.Remaining > 0f)
        {
            fill = block.Remaining / Mathf.Max(0.001f, block.MaxHold);
            timer = block.Remaining.ToString("0.0");
            status = "BLOCKING";
            color = blockingColor;
        }
        else if (block.CooldownLeft > 0f)
        {
            fill = 1f - block.CooldownLeft / Mathf.Max(0.001f, block.Cooldown);
            timer = block.CooldownLeft.ToString("0.0");
            status = "COOLDOWN";
            color = cooldownColor;
            dim = true;
        }
        else if (block.LocksActions)
        {
            status = "RECOVERING";
            dim = true;
        }
        if (radialFill != null) { radialFill.fillAmount = Mathf.Clamp01(fill); radialFill.color = color; }
        if (shieldIcon != null) shieldIcon.color = dim ? disabledIconColor : Color.white;
        if (timerText != null) timerText.text = timer;
        if (statusText != null) statusText.text = status;
    }
}
