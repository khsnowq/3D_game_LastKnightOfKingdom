using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Attach to each modal panel, not its Canvas or open button.
[DisallowMultipleComponent]
public class UIPausePanel : MonoBehaviour
{
    private static readonly HashSet<UIPausePanel> openPanels = new();
    private static float previousTimeScale = 1f;
    private static int releasedFrame = -1;
    public static bool IsPaused => openPanels.Count > 0;
    public static bool BlocksGameplayInput => SceneLoader.IsLoading || IsPaused ||
        Time.frameCount == releasedFrame || PointerOverUI();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        openPanels.Clear();
        previousTimeScale = 1f;
        releasedFrame = -1;
    }

    private void OnEnable()
    {
        if (openPanels.Count == 0) previousTimeScale = Time.timeScale;
        openPanels.Add(this);
        Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        if (!openPanels.Remove(this)) return;
        if (openPanels.Count != 0) return;
        Time.timeScale = SceneLoader.IsLoading ? 0f : previousTimeScale;
        releasedFrame = Time.frameCount;
    }

    private static bool PointerOverUI()
    {
        // Raycast now: Input System callbacks may run before EventSystem.Update.
        if (EventSystem.current == null || Mouse.current == null) return false;
        var pointer = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        foreach (var hit in hits)
            if (hit.module is GraphicRaycaster) return true;
        return false;
    }
}
