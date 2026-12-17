using UnityEngine;
public class UpgradeMerchant : MonoBehaviour
{
    [SerializeField, Min(.1f)] private float interactionDistance=3f;
    [SerializeField] private UpgradeManager.Definition[] upgrades=UpgradeManager.Defaults();
    private void Awake() => UpgradeManager.GetOrCreate().Configure(upgrades);
    public bool CanInteract => LevelManager.Instance == null && Player.Instance != null && Player.Instance.IsAlive() && Vector3.Distance(transform.position,Player.Instance.transform.position)<=interactionDistance;
    public bool Buy(UpgradeType type) => CanInteract && UpgradeManager.GetOrCreate().TryUpgrade(type);
}
