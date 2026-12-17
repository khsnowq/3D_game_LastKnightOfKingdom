using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject pauseRoot, menuPanel, settingsPanel, confirmationPanel;
    [SerializeField] private GameObject returnToDungeonButton;
    [SerializeField] private TMP_Text confirmationTitle, confirmationMessage, confirmButtonText;
    [SerializeField] private string dungeonScene = "Dungeon", mainMenuScene = "MainMenu";
    private enum Destination { None, Dungeon, MainMenu, Quit }
    private Destination destination;
    private bool InDungeon => SceneManager.GetActiveScene().name == dungeonScene;
    private bool UnfinishedBattle => !InDungeon && LevelManager.Instance != null && !LevelManager.Instance.IsLevelCompleted;
    private bool IsOpen => pauseRoot != null && pauseRoot.activeSelf;

    private void Start()
    {
        Set(pauseRoot, false);
        Set(menuPanel, true);
        Set(settingsPanel, false);
        Set(confirmationPanel, false);
        Set(returnToDungeonButton, !InDungeon);
    }
    private void Update()
    {
        if (SceneLoader.IsLoading || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (!IsOpen) Open();
        else if (destination != Destination.None) Resume();
        else if (settingsPanel != null && settingsPanel.activeSelf) CloseSettings();
        else Resume();
    }
    private static void Set(GameObject obj, bool active) { if (obj != null) obj.SetActive(active); }
    public void Toggle() { if (IsOpen) Resume(); else Open(); }
    public void Open()
    {
        if (IsOpen || SceneLoader.IsLoading || UIPausePanel.IsPaused || pauseRoot == null) return;
        destination = Destination.None;
        Set(returnToDungeonButton, !InDungeon);
        Set(menuPanel, true); Set(settingsPanel, false); Set(confirmationPanel, false);
        Set(pauseRoot, true);
        Cursor.visible = true; Cursor.lockState = CursorLockMode.None;
    }
    public void Resume()
    {
        if (SceneLoader.IsLoading) return;
        destination = Destination.None;
        Set(pauseRoot, false);
    }
    public void OpenSettings()
    {
        if (!IsOpen || SceneLoader.IsLoading || settingsPanel == null) return;
        Set(menuPanel, false); Set(settingsPanel, true);
    }
    public void CloseSettings()
    {
        if (!IsOpen || SceneLoader.IsLoading) return;
        Set(settingsPanel, false); Set(menuPanel, true);
    }
    public void ReturnToDungeon() { if (!InDungeon) Request(Destination.Dungeon); }
    public void MainMenu() => Request(Destination.MainMenu);
    public void ExitGame() => Request(Destination.Quit);
    private void Request(Destination target)
    {
        if (!IsOpen || SceneLoader.IsLoading) return;
        destination = target;
        if (!UnfinishedBattle && target != Destination.Quit) { ConfirmExit(); return; }
        if (confirmationPanel == null) { destination = Destination.None; Debug.LogError("Pause confirmation panel is missing", this); return; }
        if (confirmationTitle != null) confirmationTitle.text = UnfinishedBattle ? "ABANDON THE BATTLE?" : "LEAVE THE KINGDOM?";
        if (confirmationMessage != null) confirmationMessage.text = target == Destination.Quit
            ? "Completed progress is saved. Unfinished battle loot will be lost. Exit game?"
            : "Resources collected during this battle will be lost. Previously earned rewards will remain safe.";
        if (confirmButtonText != null) confirmButtonText.text = target == Destination.Dungeon ? "Return to Dungeon" : target == Destination.MainMenu ? "Main Menu" : "Exit Game";
        Set(menuPanel, false); Set(settingsPanel, false); Set(confirmationPanel, true);
    }
    public void CancelExit() => Resume();
    public void ConfirmExit()
    {
        if (!IsOpen || SceneLoader.IsLoading || destination == Destination.None) return;
        if (destination == Destination.Quit) { Application.Quit(); return; }
        string scene = destination == Destination.Dungeon ? dungeonScene : mainMenuScene;
        var session = GameSession.GetOrCreate();
        session.BeginGame();
        session.Load(scene, Player.Instance, retry: UnfinishedBattle);
        if (SceneLoader.IsLoading) { destination = Destination.None; Set(pauseRoot, false); }
    }
}
