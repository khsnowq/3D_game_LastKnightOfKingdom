using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class LootPickup : MonoBehaviour
{
    [SerializeField] private ResourceType resourceType;
    [SerializeField, Min(1)] private int amount = 1;
    private bool collected;
    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        var body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }
    private void OnTriggerEnter(Collider other) => TryPickup(other);
    private void OnTriggerStay(Collider other) => TryPickup(other);
    private void TryPickup(Collider other)
    {
        if (collected || other.isTrigger) return;
        var player = other.GetComponentInParent<Player>();
        if (player == null || !player.IsAlive()) return;
        if (!InventoryManager.GetOrCreate().TryCollect(resourceType, amount)) return;
        collected = true;
        player.GetComponentInChildren<PlayerAudio>()?.PlayPickup();
        Debug.Log($"Loot collected: {resourceType} x{amount}");
        Destroy(gameObject);
    }
}
