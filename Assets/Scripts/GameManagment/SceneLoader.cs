using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }
    public static bool IsLoading => Instance != null && Instance.busy;
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private CanvasGroup loadingScreen;
    [SerializeField] private Image progressFill;
    [SerializeField] private TMP_Text loadingText, percentText;
    [SerializeField] private RectTransform spinner;
    [SerializeField] private float fadeDuration = .6f, minimumLoadingTime = 1.5f, spinSpeed = 120f;
    private bool busy;
    private readonly string[] messages = { "Sharpening your blade", "Preparing your knight for battle", "The kingdom awaits its hero", "Your next adventure awaits" };
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject);
        SetGroup(fade, 0, false); SetGroup(loadingScreen, 0, false);
    }
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public static bool TryLoad(string scene)
    {
        if (IsLoading || string.IsNullOrWhiteSpace(scene) || !Application.CanStreamedLevelBeLoaded(scene)) return false;
        if (Instance == null)
        {
            var prefab = Resources.Load<SceneLoader>("SceneLoader");
            if (prefab == null) { Debug.LogError("Missing Resources/SceneLoader prefab"); return false; }
            Instantiate(prefab);
        }
        Instance.busy = true;
        Instance.StartCoroutine(Instance.Transition(scene));
        return true;
    }
    private static void SetGroup(CanvasGroup group, float alpha, bool block)
    {
        if (group == null) return;
        group.alpha = alpha; group.blocksRaycasts = block; group.interactable = false;
    }
    private IEnumerator Fade(float from, float to)
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            SetGroup(fade, Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / fadeDuration))), true);
            yield return null;
        }
        SetGroup(fade, to, true);
    }
    private IEnumerator Transition(string scene)
    {
        Time.timeScale = 0;
        yield return Fade(0, 1);
        SetGroup(loadingScreen, 1, true);
        SetProgress(0);
        string message = messages[Random.Range(0, messages.Length)];
        if (loadingText != null) loadingText.text = message + "...";
        yield return Fade(1, 0);
        var operation = SceneManager.LoadSceneAsync(scene);
        operation.allowSceneActivation = false;
        float elapsed = 0, shown = 0;
        while (operation.progress < .9f || elapsed < minimumLoadingTime || shown < .999f)
        {
            elapsed += Time.unscaledDeltaTime;
            float target = Mathf.Min(Mathf.Clamp01(operation.progress / .9f), Mathf.Clamp01(elapsed / Mathf.Max(.01f, minimumLoadingTime)));
            shown = Mathf.MoveTowards(shown, target, Time.unscaledDeltaTime * 1.5f);
            SetProgress(shown);
            if (spinner != null) spinner.Rotate(0, 0, -spinSpeed * Time.unscaledDeltaTime);
            if (loadingText != null) loadingText.text = message + new string('.', 1 + (int)(elapsed * 2) % 3);
            yield return null;
        }
        SetProgress(1);
        yield return Fade(0, 1);
        operation.allowSceneActivation = true;
        while (!operation.isDone) yield return null;
        yield return null;
        Time.timeScale = 0;
        SetGroup(loadingScreen, 0, false);
        yield return Fade(1, 0);
        SetGroup(fade, 0, false);
        Time.timeScale = UIPausePanel.IsPaused ? 0 : 1;
        busy = false;
    }
    private void SetProgress(float value)
    {
        if (progressFill != null) progressFill.fillAmount = value;
        if (percentText != null) percentText.text = Mathf.RoundToInt(value * 100) + "%";
    }
}
