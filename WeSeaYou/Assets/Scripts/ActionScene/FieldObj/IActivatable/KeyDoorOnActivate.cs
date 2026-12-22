using UnityEngine;

public class KeyDoorOnActivate : MonoBehaviour, IActivatable
{
    [SerializeField] private StageItemData keyItem;
    private bool opened;

    public void Activate()
    {
        if (opened) return;
        SEManager_Nana.Instance.PlaySE(GameAssetManager.Instance.GameAssets.decideSE);
        if (!PublicStaticItem.ContainsStageItem(keyItem))
        {
            return;
        }

        opened = true;
        PublicStaticItem.RemoveStageItem(keyItem);
        DestroyActivator.DestroyInGame(gameObject);
    }
}
