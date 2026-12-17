using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class BossHUD : MonoBehaviour
{
    [SerializeField] private NecromancerBoss boss;
    [SerializeField] private GameObject bossRoot;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text phaseText, barrierText;
    private void Start() { if (!boss) boss = FindFirstObjectByType<NecromancerBoss>(); }
    private void LateUpdate()
    {
        bool visible = boss && !boss.IsDead && Player.Instance && Player.Instance.IsAlive();
        if (bossRoot && bossRoot.activeSelf != visible) bossRoot.SetActive(visible);
        if (!visible) return;
        if (healthBar) { healthBar.minValue = 0; healthBar.maxValue = boss.MaxHealth; healthBar.value = boss.CurrentHealth; }
        if (phaseText) phaseText.text = boss.Phase == 3 ? "PHASE III — DEATH'S WRATH" : (boss.Phase == 1 ? "PHASE I — DARK SORCERY" : "PHASE II — ARMY OF THE DEAD");
        if (barrierText) { barrierText.gameObject.SetActive(boss.IsBarrierActive); barrierText.text = $"SOUL BARRIER — MINIONS: {boss.LivingMinions}"; }
        if (healthText) healthText.text = $"{boss.CurrentHealth} / {boss.MaxHealth}";
    }
}
