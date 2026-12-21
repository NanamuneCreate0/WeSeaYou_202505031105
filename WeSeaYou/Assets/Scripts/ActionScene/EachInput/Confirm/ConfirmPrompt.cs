using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmPrompt : MonoBehaviour
{
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private Sprite[] cross, circle;
    [SerializeField, Min(0.05f)] private float frameSeconds = 0.35f;

    private ConfirmActivator target;
    private Image icon;
    private float shownAt;

    private void Awake()
    {
        if (!promptText) return;
        // Keep the text-only prompt in scenes without button sprites.
        if (cross?.Length == 2 && circle?.Length == 2)
        {
            const float gap = 6f;
            icon = new GameObject("DecideButton", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            icon.gameObject.layer = promptText.gameObject.layer;
            icon.raycastTarget = false;
            var rect = icon.rectTransform;
            rect.SetParent(promptText.transform, false);
            icon.sprite = cross[0];
            icon.SetNativeSize();
            float size = rect.rect.width;
            float width = promptText.GetPreferredValues(promptText.text).x;
            promptText.margin = new Vector4(size + gap, 0, 0, 0);
            rect.anchoredPosition = new Vector2(-Mathf.Round((width + gap) / 2f), 0);
        }
        SetVisible(false);
    }

    public void UpdateTarget(ConfirmActivator next)
    {
        target = next;
        shownAt = Time.unscaledTime;
        SetVisible(target != null);
        if (target) UpdateIcon();
    }

    public void ClearTarget()
    {
        target = null;
        SetVisible(false);
    }

    private void LateUpdate()
    {
        if (target) UpdateIcon();
        else if (!ReferenceEquals(target, null)) ClearTarget(); // Destroyed during activation.
    }

    private void UpdateIcon()
    {
        if (!icon) return;
        var decide = InputManager.Instance.actions.Player.Decide;
        bool east = decide.bindings[0].effectivePath == "<Gamepad>/buttonEast";
        int frame = Mathf.FloorToInt((Time.unscaledTime - shownAt) / frameSeconds) % 2;
        icon.sprite = east ? circle[frame] : cross[frame];
    }

    private void SetVisible(bool visible)
    {
        if (!promptText) return;
        promptText.alpha = visible ? 1f : 0f;
        if (icon) icon.enabled = visible;
    }
}
