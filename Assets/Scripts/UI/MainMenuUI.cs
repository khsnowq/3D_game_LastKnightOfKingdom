using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private string dungeonScene = "Dungeon";
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject newGameConfirmation, settingsPanel, exitConfirmation;
    private bool HasGame => SaveSystem.HasSave;
    private void Start()
    {
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
        Set(newGameConfirmation, false); Set(settingsPanel, false); Set(exitConfirmation, false);
        if (continueButton != null) continueButton.interactable = HasGame;
    }
    private static void Set(GameObject panel, bool active) { if (panel != null) panel.SetActive(active); }
    public void ContinueGame() { if (!SceneLoader.IsLoading && SaveSystem.Load()) SceneLoader.TryLoad(dungeonScene); }
    public void NewGame()
    {
        if (SceneLoader.IsLoading) return;
        if (HasGame) Set(newGameConfirmation, true); else ConfirmNewGame();
    }
    public void ConfirmNewGame()
    {
        if (!SceneLoader.TryLoad(dungeonScene)) return;
        GameSession.GetOrCreate().ResetProgress();
        Set(newGameConfirmation, false);
    }
    public void CancelNewGame() => Set(newGameConfirmation, false);
    public void OpenSettings() => Set(settingsPanel, true);
    public void CloseSettings() => Set(settingsPanel, false);
    public void ExitGame() => Set(exitConfirmation, true);
    public void CancelExit() => Set(exitConfirmation, false);
    public void ConfirmExit() { Application.Quit(); }
}
