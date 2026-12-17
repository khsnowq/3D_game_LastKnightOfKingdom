using UnityEngine;
using System;
public class CombatVFX : MonoBehaviour
{
    [SerializeField] private TrailRenderer normalTrail, ultimateTrail;
    [SerializeField] private GameObject ultimateAura;
    [SerializeField] private ParticleSystem hitPrefab, ultimateHitPrefab;
    [SerializeField] private GameObject activationPrefab;
    [SerializeField] private Transform activationPoint;
    private Player player;
    private void Awake() { player = GetComponentInParent<Player>(); }
    private void OnEnable()
    {
        if (player) { player.OnUltimateActivated += Activated; player.OnUltimateEnded += Ended; player.OnPlayerDeath += Ended; }
        EndSwing(); if (ultimateAura) ultimateAura.SetActive(player && player.IsUltimateActive);
    }
    private void OnDisable()
    {
        if (player) { player.OnUltimateActivated -= Activated; player.OnUltimateEnded -= Ended; player.OnPlayerDeath -= Ended; }
        EndSwing(); if (ultimateAura) ultimateAura.SetActive(false);
    }
    public void StartSwing() { EndSwing(); var trail = player && player.IsUltimateActive && ultimateTrail ? ultimateTrail : normalTrail; if (trail) { trail.Clear(); trail.emitting = true; } }
    public void EndSwing() { if (normalTrail) normalTrail.emitting = false; if (ultimateTrail) ultimateTrail.emitting = false; }
    public void Hit(Vector3 point) { Spawn(player && player.IsUltimateActive && ultimateHitPrefab ? ultimateHitPrefab : hitPrefab, point); }
    private void Activated(object sender, EventArgs e) { if (ultimateAura) ultimateAura.SetActive(true); if (activationPrefab) { var fx = Instantiate(activationPrefab, activationPoint ? activationPoint.position : transform.position, transform.rotation); Destroy(fx, 5f); } }
    private void Ended(object sender, EventArgs e) { if (ultimateAura) ultimateAura.SetActive(false); EndSwing(); }
    private void Spawn(ParticleSystem prefab, Vector3 point) { if (!prefab) return; var fx = Instantiate(prefab, point, transform.rotation); Destroy(fx.gameObject, 5f); }
}
