using UnityEngine;

public class MerchantDebug : MonoBehaviour
{
    private Merchant merchant;

    private void Start()
    {
        merchant = GetComponent<Merchant>();
        InvokeRepeating(nameof(CheckMerchant), 1f, 3f);
    }

    private void CheckMerchant()
    {
        Player player = Player.Instance;

        Debug.Log(
            $"MERCHANT DEBUG\n" +
            $"LevelManager exists: {LevelManager.Instance != null}\n" +
            $"Player exists: {player != null}\n" +
            $"Player alive: {(player != null && player.IsAlive())}\n" +
            $"Distance: {(player != null ? Vector3.Distance(transform.position, player.transform.position) : -1f)}\n" +
            $"CanInteract: {merchant.CanInteract}"
        );
    }
}