using UnityEngine;
using UnityEngine.UI;

public class CollectionItemDisplayer : MonoBehaviour
{
    [SerializeField] private Transform parent;
    [SerializeField] private Image itemPrefab;

    private void OnEnable()
    {
        PublicStaticItem.OnCollectionItemChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        PublicStaticItem.OnCollectionItemChanged -= Refresh;
    }

    private void Refresh()
    {
        foreach (Transform child in parent)
        {
            Destroy(child.gameObject);
        }

        foreach (CollectionItemData item in PublicStaticItem.CollectionItemList)
        {
            Image slot = Instantiate(itemPrefab, parent);
            slot.enabled = false;
            var icon = new GameObject("Treasure", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            icon.gameObject.layer = slot.gameObject.layer;
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            icon.sprite = item.sprite;
            var rect = icon.rectTransform;
            rect.SetParent(slot.transform, false);
            rect.SetAsFirstSibling();
            // The three 32px chest sprites have their visible center at (17.5, 6.5) from bottom left.
            rect.anchorMin = new Vector2(-1.5f, 9.5f) / 32f;
            rect.anchorMax = rect.anchorMin + Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
