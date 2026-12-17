using System;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioClip[] footsteps, swings, hurt, death, ultimate, pickup;
    private AudioSource source;
    private Player player;
    private CharacterController controller;
    private bool paused;
    private void Awake()
    {
        source = GetComponent<AudioSource>();
        player = GetComponentInParent<Player>();
        if (player != null) controller = player.GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        if (player == null) return;
        player.OnPlayerDeath += OnDeath;
        player.OnUltimateActivated += OnUltimate;
    }
    private void OnDisable()
    {
        if (player != null) { player.OnPlayerDeath -= OnDeath; player.OnUltimateActivated -= OnUltimate; }
        if (source != null) source.Stop();
        paused = false;
    }
    private void Update()
    {
        bool shouldPause = (UIPausePanel.IsPaused || SceneLoader.IsLoading) && player != null && player.IsAlive();
        if (shouldPause == paused) return;
        paused = shouldPause;
        if (paused) source.Pause(); else source.UnPause();
    }
    private void Play(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        var clip = clips[UnityEngine.Random.Range(0, clips.Length)];
        if (clip != null) source.PlayOneShot(clip);
    }
    private bool CanPlay => player != null && player.IsAlive() && !UIPausePanel.IsPaused && !SceneLoader.IsLoading;
    public void PlayFootstep()
    {
        if (!CanPlay || controller == null || !controller.isGrounded) return;
        Vector3 v = controller.velocity; v.y = 0;
        if (v.sqrMagnitude > .04f) Play(footsteps);
    }
    public void PlaySwing() { if (CanPlay) Play(swings); }
    public void PlayHurt() { if (CanPlay) Play(hurt); }
    public void PlayPickup() { if (CanPlay) Play(pickup); }
    private void OnUltimate(object sender, EventArgs e) { if (CanPlay) Play(ultimate); }
    private void OnDeath(object sender, EventArgs e) { source.Stop(); paused = false; Play(death); }
}
