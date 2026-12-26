using UnityEngine;
using UnityEngine.UI;

public enum HintKey { A, S, D, Z, X, C, R, Left, Right, Down, Tab, Space }

public sealed class KeyboardHints : ScriptableObject
{
    public Sprite[] field, tv;
    public Sprite scanlines, push, button;
    private static KeyboardHints instance;
    public static KeyboardHints Instance => instance ? instance : instance = Resources.Load<KeyboardHints>("KeyboardHints");
    public static bool Active => PublicStaticStatus.IsKeyboardControl;

    public static bool CancelPressed =>
        Nana2Controls.Actions?.Player.Get().FindAction("Cancel")?.IsPressed() == true;

    public static Sprite Key(HintKey key, bool down = false, bool television = false)
    {
        var sprites = television ? Instance.tv : Instance.field;
        return sprites[2 * (int)key + (down ? 1 : 0)];
    }

    public static Image AddKey(Image parent, Vector2 size, float y)
    {
        var key = new GameObject("Keyboard", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        key.gameObject.layer = parent.gameObject.layer;
        key.raycastTarget = false;
        var rect = key.rectTransform;
        rect.SetParent(parent.transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.up * y;
        return key;
    }

    // The bottom 11 pixels of UI_Key_Cancel contain the caption.
    public static Image ConfigureCancel(Image image, Image key)
    {
        if (!key) key = AddKey(image, Vector2.one * 48, 57);
        key.enabled = Active;
        image.type = Active ? Image.Type.Filled : Image.Type.Simple;
        image.fillMethod = Image.FillMethod.Vertical;
        image.fillOrigin = (int)Image.OriginVertical.Bottom;
        var pad = UnityEngine.Sprites.DataUtility.GetPadding(image.sprite);
        image.fillAmount = Active ? (11 - pad.y) / (32 - pad.y - pad.w) : 1;
        if (Active) key.sprite = Key(HintKey.X);
        return key;
    }
}
