using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class ScenePortal : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private bool requireLevelCompleted;
    private bool loading;

    private void Awake()
    {
        if (!string.IsNullOrWhiteSpace(targetScene)) GameSession.GetOrCreate().InitializeProgress(targetScene);
        if (!GetComponent<Collider>().isTrigger)
            Debug.LogError("Portal: enable Is Trigger", this);
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Portal trigger: {other.name}", this);
        TryEnter(other);
    }
    private void OnTriggerStay(Collider other) => TryEnter(other);

    private void TryEnter(Collider other)
    {
        if (loading) return;
        Player player = other.GetComponentInParent<Player>();
        if (player == null || !player.IsAlive()) return;
        if (requireLevelCompleted && (LevelManager.Instance == null ||
            !LevelManager.Instance.IsLevelCompleted)) return;
        var session = GameSession.GetOrCreate();
        if (session.IsCampaignCompleted) return;
        session.InitializeProgress(targetScene);
        Debug.Log($"Portal session {session.GetInstanceID()}: completed={session.CurrentLevelIndex}, next={session.CurrentLevelScene}", this);
        string destination = session.CurrentLevelScene;
        if (string.IsNullOrWhiteSpace(destination) ||
            !Application.CanStreamedLevelBeLoaded(destination))
        {
            Debug.LogError($"Portal scene is not in the build: {destination}", this);
            loading = true;
            return;
        }
        loading = true;
        Debug.Log($"Portal: loading {destination}", this);
        session.Load(destination, player);
    }
}