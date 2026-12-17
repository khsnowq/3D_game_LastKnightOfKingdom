using UnityEngine;
public class NecromancerVisual : MonoBehaviour
{
    private NecromancerBoss boss;
    private void Awake() { boss = GetComponentInParent<NecromancerBoss>(); }
    public void ReleaseMagic() { if (boss) boss.ReleaseMagic(); }
    public void FinishCast() { if (boss) boss.FinishCast(); }
}
