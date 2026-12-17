using UnityEngine;
public class DarkMagicProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 9f, lifetime = 4f, radius = 0.18f;
    [SerializeField] private LayerMask collisionMask = ~0;
    private NecromancerBoss owner;
    private Vector3 direction;
    private int damage;
    public void Initialize(NecromancerBoss source, Vector3 dir, int amount) { owner = source; direction = dir; damage = amount; }
    private void Update()
    {
        Player p = Player.Instance;
        if (!owner || owner.IsDead || !p || !p.IsAlive()) { Destroy(gameObject); return; }
        if (UIPausePanel.IsPaused || SceneLoader.IsLoading) return;
        lifetime -= Time.deltaTime;
        if (lifetime <= 0) { Destroy(gameObject); return; }
        float step = speed * Time.deltaTime;
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, radius, direction, step, collisionMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a,b) => a.distance.CompareTo(b.distance));
        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(owner.transform) || hit.collider.GetComponentInParent<EnemyEntity>()) continue;
            Player target = hit.collider.GetComponentInParent<Player>();
            if (target) target.TakeDamage(owner.transform, damage);
            Destroy(gameObject); return;
        }
        transform.position += direction * step;
    }
}
