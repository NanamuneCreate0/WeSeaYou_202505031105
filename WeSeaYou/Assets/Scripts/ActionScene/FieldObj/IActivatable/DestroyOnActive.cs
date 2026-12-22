using UnityEngine;

public class DestroyOnActivate : MonoBehaviour, IActivatable
{
    private bool activated;

    public void Activate()
    {
        if (activated) return;
        activated = true;

        // Share the hit guard when a block can also be destroyed directly by a bomb.
        if (TryGetComponent<BombBreakable>(out var block))
            block.OnBombHit();
        else
            BombBreakable.Explode(gameObject);
    }
}
