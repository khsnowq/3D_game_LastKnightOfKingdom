using UnityEngine;
public class BlockAnimationEvents : MonoBehaviour {
    private PlayerBlock block;
    private void Awake() { block = GetComponentInParent<PlayerBlock>(); }
    public void ShieldRaised() { if (block) block.ShieldRaised(); }
    public void BlockExitFinished() { if (block) block.FinishExit(); }
}
