using UnityEngine;
public class BossAudioCleanup : MonoBehaviour
{
    private AudioSource source;
    private void Awake() { source = GetComponent<AudioSource>(); }
    private void Update() { if (!source || !source.isPlaying) Destroy(gameObject); }
}
