using System;
using UnityEngine;

[RequireComponent(typeof(EnemyEntity), typeof(AudioSource))]
public class EnemyAudio : MonoBehaviour
{
    [SerializeField] private AudioClip[] idleClips, attackClips, hurtClips, deathClips;
    [SerializeField] private Vector2 idleInterval = new Vector2(4f, 9f);
    [SerializeField, Min(0)] private float audibleDistance = 15f;
    private EnemyEntity enemy;
    private AudioSource source;
    private float timer;
    private bool paused;
    private void Awake()
    {
        enemy = GetComponent<EnemyEntity>();
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.ignoreListenerPause = false;
        ResetTimer();
    }
    private void OnEnable() { enemy.OnTakeHit += Hurt; enemy.OnDeath += Death; }
    private void OnDisable() { enemy.OnTakeHit -= Hurt; enemy.OnDeath -= Death; source.Stop(); paused = false; }
    private void ResetTimer() { timer = UnityEngine.Random.Range(Mathf.Max(.1f, idleInterval.x), Mathf.Max(Mathf.Max(.1f, idleInterval.x), idleInterval.y)); }
    private void Update()
    {
        bool shouldPause = Time.timeScale == 0f;
        if (shouldPause != paused) { paused = shouldPause; if (paused) source.Pause(); else source.UnPause(); }
        if (paused || enemy.IsDead) return;
        timer -= Time.deltaTime;
        if (timer > 0) return;
        ResetTimer();
        if (!source.isPlaying) Play(idleClips);
    }
    private void Play(AudioClip[] clips)
    {
        if (Time.timeScale == 0f || clips == null || clips.Length == 0) return;
        if (Player.Instance == null || Vector3.Distance(transform.position, Player.Instance.transform.position) > audibleDistance) return;
        AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];
        if (clip != null) source.PlayOneShot(clip);
    }
    public void PlayAttack() { if (!enemy.IsDead) Play(attackClips); }
    private void Hurt(object sender, EventArgs args) { if (enemy.CurrentHealth > 0) Play(hurtClips); }
    private void Death(object sender, EventArgs args) { source.Stop(); Play(deathClips); }
}
