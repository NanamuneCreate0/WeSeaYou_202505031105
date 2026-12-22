using UnityEngine;

public class BombBreakable : MonoBehaviour, IBombTarget
{
    private bool exploded;

    public void OnBombHit()
    {
        if (exploded) return;
        exploded = true;
        Explode(gameObject);
    }

    public static void Explode(GameObject source)
    {
        SEManager_Nana.Instance.PlaySE(GameAssetManager.Instance.GameAssets.bombSE);
        Instantiate(
            GameAssetManager.Instance.GameAssets.bombHitboxPrefab2,
            source.transform.position,
            Quaternion.identity);
        DestroyActivator.DestroyInGame(source);
    }
}
