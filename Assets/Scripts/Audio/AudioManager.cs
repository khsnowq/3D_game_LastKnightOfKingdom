using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public enum UIAudioCue { Click, Trade, Upgrade, Error }
public enum AudioCategory { Music, Enemies, Player, UI }

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip mainMenuMusic, dungeonMusic, battleMusic;
    [SerializeField] private string mainMenuScene = "MainMenu", dungeonScene = "Dungeon";
    [Header("Boss Music")]
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private string bossScene = "BossLevel";
    [SerializeField, Min(0)] private float fadeDuration = .6f;
    private readonly float[] defaults = { .7f, .85f, .8f, .6f };
    private readonly string[] parameters = { "MusicVolume", "EnemiesVolume", "PlayerVolume", "UIVolume" };
    private readonly float[] volumes = new float[4];
    private readonly bool[] enabledCategories = new bool[4];
    [Header("UI Effects")]
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioClip clickClip, tradeClip, upgradeClip, errorClip;
    public void PlayUI(UIAudioCue cue)
    {
        if (uiSource == null) return;
        AudioClip clip = cue == UIAudioCue.Trade ? tradeClip : cue == UIAudioCue.Upgrade ? upgradeClip : cue == UIAudioCue.Error ? errorClip : clickClip;
        if (clip != null) uiSource.PlayOneShot(clip);
    }
    private Coroutine transition;
    private AudioClip requestedClip;
    private bool initialized;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap() => GetOrCreate();
    public static AudioManager GetOrCreate()
    {
        if (Instance != null) return Instance;
        var prefab = Resources.Load<AudioManager>("AudioManager");
        if (prefab == null) { Debug.LogError("Missing Resources/AudioManager prefab"); return null; }
        return Instantiate(prefab);
    }
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject);
        for (int i = 0; i < 4; i++)
        {
            volumes[i] = Mathf.Clamp01(PlayerPrefs.GetFloat("Audio.Volume." + i, defaults[i]));
            enabledCategories[i] = PlayerPrefs.GetInt("Audio.Enabled." + i, 1) != 0;
        }
        if (musicSource != null) { musicSource.playOnAwake = false; musicSource.loop = true; musicSource.spatialBlend = 0; musicSource.Stop(); }
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void Start()
    {
        initialized = true;
        for (int i = 0; i < 4; i++) Apply(i);
        SelectMusic(SceneManager.GetActiveScene().name);
    }
    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded; Instance = null;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { if (initialized) SelectMusic(scene.name); }
    private void SelectMusic(string scene)
    {
        if (musicSource == null) return;
        var clip = scene == mainMenuScene ? mainMenuMusic : scene == dungeonScene ? dungeonMusic : scene == bossScene && bossMusic != null ? bossMusic : battleMusic;
        if (requestedClip == clip && (transition != null || musicSource.isPlaying)) return;
        requestedClip = clip;
        if (transition != null) StopCoroutine(transition);
        transition = StartCoroutine(ChangeMusic(clip));
    }
    private IEnumerator ChangeMusic(AudioClip clip)
    {
        if (musicSource.isPlaying && musicSource.clip != clip) yield return FadeTo(0);
        if (musicSource.clip != clip || !musicSource.isPlaying)
        {
            musicSource.Stop(); musicSource.clip = clip; musicSource.volume = 0;
            if (clip != null) musicSource.Play();
        }
        if (clip != null) yield return FadeTo(1);
        transition = null;
    }
    private IEnumerator FadeTo(float target)
    {
        float start = musicSource.volume, elapsed = 0;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }
        musicSource.volume = target;
    }
    public float GetVolume(AudioCategory category) => volumes[(int)category];
    public bool IsEnabled(AudioCategory category) => enabledCategories[(int)category];
    public void SetVolume(AudioCategory category, float value)
    {
        int i = (int)category; volumes[i] = Mathf.Clamp01(value); Apply(i); Store(i);
    }
    public void SetEnabled(AudioCategory category, bool value)
    {
        int i = (int)category; enabledCategories[i] = value; Apply(i); Store(i); PlayerPrefs.Save();
    }
    public void ResetDefaults()
    {
        for (int i = 0; i < 4; i++) { volumes[i] = defaults[i]; enabledCategories[i] = true; Apply(i); Store(i); }
        PlayerPrefs.Save();
    }
    private void Store(int i) { PlayerPrefs.SetFloat("Audio.Volume." + i, volumes[i]); PlayerPrefs.SetInt("Audio.Enabled." + i, enabledCategories[i] ? 1 : 0); }
    private void Apply(int i)
    {
        if (!initialized || mixer == null) return;
        float v = enabledCategories[i] ? volumes[i] : 0;
        if (!mixer.SetFloat(parameters[i], v <= .0001f ? -80 : 20 * Mathf.Log10(v))) Debug.LogWarning("Missing exposed mixer parameter: " + parameters[i], this);
    }
    private void OnApplicationQuit() => PlayerPrefs.Save();
    private void OnApplicationPause(bool paused) { if (paused) PlayerPrefs.Save(); }
}
