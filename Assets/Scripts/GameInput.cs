using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private PlayerInputActions playerInputActions;
    public PlayerInputActions PlayerInputActions => playerInputActions;

    private void Awake()
    {
        Instance = this;
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();
    }

    public Vector2 GetMovementVector()
    {
        return playerInputActions.Player.Move.ReadValue<Vector2>();
    }

    public bool IsRunPressed()
    {
        return playerInputActions.Player.Run.IsPressed();
    }

    public bool IsBlockPressed()
    {
        return playerInputActions != null && playerInputActions.Player.Block.IsPressed();
    }

    public void DisableMovement()
    {
        if (playerInputActions != null)
            playerInputActions.Disable();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (playerInputActions != null)
        {
            playerInputActions.Disable();
            playerInputActions.Dispose();
        }
    }
}