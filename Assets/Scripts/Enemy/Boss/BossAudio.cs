using UnityEngine;
using UnityEngine.Audio;

public class BossAudio : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip boltClip, groundClip, summonClip, barrierClip, barrierBreakClip, pulseClip, teleportClip, hurtClip, deathClip;
    [SerializeField, Min(0)] private float hurtInterval = 0.35f;
    private float nextHurt;
    private void Awake() { if (!source) source = GetComponent<AudioSource>(); }
    private void Play(AudioClip clip) { if (source && clip) source.PlayOneShot(clip); }
    public void PlayBolt() => Play(boltClip);
    public void PlayGround() => Play(groundClip);
    public void PlaySummon() => Play(summonClip);
    public void PlayBarrier(bool active) => Play(active ? barrierClip : barrierBreakClip);
    public void PlayPulse() => Play(pulseClip);
    public void PlayHurt() { if (Time.time < nextHurt) return; nextHurt = Time.time + hurtInterval; Play(hurtClip); }
    public void PlayDeath() { if (source) source.Stop(); Play(deathClip); }
    public void PlayTeleport(Vector3 oldPosition, Vector3 newPosition)
    {
        if (!source) return;
        PlayAt(teleportClip, source.outputAudioMixerGroup, oldPosition, source.volume);
        PlayAt(teleportClip, source.outputAudioMixerGroup, newPosition, source.volume);
    }
    public static void PlayAt(AudioClip clip, AudioMixerGroup output, Vector3 position, float volume)
    {
        if (!clip || !output) return;
        var go = new GameObject("Boss One Shot Audio");
        go.transform.position = position;
        var audio = go.AddComponent<AudioSource>();
        audio.playOnAwake = false; audio.spatialBlend = 1f;
        audio.outputAudioMixerGroup = output; audio.volume = volume;
        audio.minDistance = 3f; audio.maxDistance = 25f;
        audio.clip = clip; audio.Play();
        go.AddComponent<BossAudioCleanup>();
    }
}
