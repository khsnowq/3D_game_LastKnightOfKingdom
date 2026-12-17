using UnityEngine;
public class CursedGround : MonoBehaviour
{
    [SerializeField] private float warningTime = 1.5f, radius = 2f;
    [SerializeField] private GameObject warningVisual, explosionPrefab;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private UnityEngine.Audio.AudioMixerGroup explosionOutput;
    [SerializeField, Range(0, 1)] private float explosionVolume = 1f;
    private NecromancerBoss owner;
    private int damage;
    public void Initialize(NecromancerBoss source, int amount) { owner = source; damage = amount; }
    private void Update()
    {
        Player p = Player.Instance;
        if (!owner || owner.IsDead || !p || !p.IsAlive()) { Destroy(gameObject); return; }
        if (UIPausePanel.IsPaused || SceneLoader.IsLoading) return;
        warningTime -= Time.deltaTime;
        if (warningTime > 0) return;
        Vector3 delta = p.transform.position - transform.position;
        if (Mathf.Abs(delta.y) < 2f && new Vector2(delta.x, delta.z).magnitude <= radius) p.TakeDamage(owner.transform, damage);
        BossAudio.PlayAt(explosionClip, explosionOutput, transform.position, explosionVolume);
        if (explosionPrefab) Destroy(Instantiate(explosionPrefab, transform.position, Quaternion.identity), 5f);
        Destroy(gameObject);
    }
    private void OnDrawGizmosSelected() { Gizmos.color = Color.magenta; Gizmos.DrawWireSphere(transform.position, radius); }
}
