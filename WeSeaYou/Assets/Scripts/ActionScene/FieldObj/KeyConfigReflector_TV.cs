using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public class KeyConfigReflector_TV : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int tvNumber;

    [Header("TV02 / TV03")]
    [SerializeField] private RuntimeAnimatorController easy;
    [SerializeField] private RuntimeAnimatorController advanced;
    [SerializeField] private RuntimeAnimatorController routineEasy;
    [SerializeField] private RuntimeAnimatorController routineAdvanced;

    [Header("TVButtons (released, pressed)")]
    [SerializeField] private SpriteRenderer button;
    [SerializeField] private Sprite[] normal;
    [SerializeField] private Sprite[] swapped;

    [Header("TV04 / TV06 - right-hand hints")]
    [SerializeField] private Sprite cross, crossDown, circle, circleDown;
    [SerializeField] private Sprite triangle, square;

    private SpriteRenderer decideHint, cancelHint;
    private SpriteRenderer screen;
    private Sprite lastFrame;
    private Sprite[] icons;
    private SpriteRenderer key, secondKey, backdrop, pushLabel, buttonLabel;

    // Reuse the original lettering around the wider Space key on TV02.
    private SpriteRenderer Caption(Sprite sprite, int x)
    {
        var caption = Overlay(sprite.name, 2);
        caption.sprite = sprite;
        caption.transform.localPosition = new Vector3(x, 89, 0) / 32f;
        return caption;
    }

    private SpriteRenderer Overlay(string label, int order)
    {
        var child = new GameObject(label);
        child.layer = gameObject.layer;
        child.transform.SetParent(transform, false);
        var renderer = child.AddComponent<SpriteRenderer>();
        renderer.sharedMaterial = screen.sharedMaterial;
        renderer.sortingLayerID = screen.sortingLayerID;
        renderer.sortingOrder = screen.sortingOrder + order;
        return renderer;
    }

    private void HideKeyboard()
    {
        if (key) key.enabled = backdrop.enabled = false;
        if (secondKey) secondKey.enabled = false;
        if (pushLabel) pushLabel.enabled = buttonLabel.enabled = false;
    }

    // Pixel offsets from the Aseprite canvas pivot. Cover the baked glyph,
    // including the exposed edge when the replacement key moves down.
    private void ShowKey(HintKey glyph, bool down, int x, int y = 97)
    {
        if (!key)
        {
            backdrop = Overlay("Screen background", 1);
            backdrop.sprite = KeyboardHints.Instance.scanlines;
            key = Overlay("Keyboard", 2);
        }
        key.enabled = backdrop.enabled = true;
        key.sprite = KeyboardHints.Key(glyph, down, true);
        key.transform.localPosition = backdrop.transform.localPosition = new Vector3(x, y, 0) / 32f;
        backdrop.transform.localScale = Vector3.one;
    }

    private void ShowKeyboard(int index, bool pressed)
    {
        switch (tvNumber)
        {
            case 1: ShowKey(HintKey.C, pressed, -26); break;
            case 2 when index < 8:
                // Space replaces both the pad glyph and its double-tap suffix.
                ShowKey(HintKey.Space, pressed, -34);
                backdrop.transform.localPosition = new Vector3(-24, 97, 0) / 32f;
                backdrop.transform.localScale = new Vector3(94f / 16, 1, 1);
                if (!pushLabel)
                {
                    pushLabel = Caption(KeyboardHints.Instance.push, -84);
                    buttonLabel = Caption(KeyboardHints.Instance.button, -8);
                }
                pushLabel.enabled = buttonLabel.enabled = true;
                break;
            case 2:
                ShowKey(HintKey.Left, index >= 14, -40);
                if (!secondKey) secondKey = Overlay("Right", 2);
                secondKey.enabled = true;
                secondKey.sprite = KeyboardHints.Key(HintKey.Right, index >= 9 && index <= 12, true);
                secondKey.transform.localPosition = new Vector3(-20, 97, 0) / 32f;
                backdrop.transform.localPosition = new Vector3(-30, 97, 0) / 32f;
                backdrop.transform.localScale = new Vector3(36f / 16, 1, 1);
                break;
            case 3: ShowKey(HintKey.Down, index is 1 or 2 or >= 10 and <= 13, -30); break;
            case 4:
            case 6: ShowKey(HintKey.S, pressed, -26); break;
            case 7 when index >= 8:
                ShowKey(HintKey.R, index is >= 9 and <= 11 or >= 14 and <= 17, -21, 73);
                break;
            case 8:
            case 9: ShowKey(HintKey.S, false, -73); break;
        }
    }

    private void Awake()
    {
        screen = GetComponent<SpriteRenderer>();
        if (button && tvNumber is 4 or 6)
        {
            decideHint = CreateHint("Decide", 82);
            cancelHint = CreateHint("Cancel", 42);
        }
    }

    private SpriteRenderer CreateHint(string label, int y)
    {
        // Match the existing TV overlay's material and sorting order.
        var hint = Instantiate(button, button.transform.parent);
        hint.name = label;
        hint.transform.localPosition = new Vector3(9, y, 0) / 32f;
        hint.enabled = false;
        return hint;
    }

    private void OnEnable()
    {
        PublicStaticStatus.ChangeKeyConfig += ApplyKeyConfig;
        ApplyKeyConfig();
    }

    private void OnDisable()
    {
        PublicStaticStatus.ChangeKeyConfig -= ApplyKeyConfig;
        if (button) button.enabled = false;
        HideHints();
        HideKeyboard();
    }

    private void HideHints()
    {
        if (decideHint) decideHint.enabled = cancelHint.enabled = false;
    }

    private void ApplyKeyConfig()
    {
        bool routine = PublicStaticStatus.UseSkillRoutine;
        bool simple = PublicStaticStatus.UseEasyUtyuSkill;
        bool swap = PublicStaticStatus.SwapABXY;
        if (tvNumber == 2 || tvNumber == 3)
        {
            var controller = tvNumber == 2 && routine
                ? (simple ? routineEasy : routineAdvanced)
                : (simple ? easy : advanced);
            var animator = GetComponent<Animator>();
            if (animator.runtimeAnimatorController != controller)
                animator.runtimeAnimatorController = controller;
        }

        if (!button)
        {
            UpdateButton(screen.sprite);
            return;
        }
        if (tvNumber == 2)
        {
            // The two activation captions have different widths.
            var position = button.transform.localPosition;
            position.x = (routine ? -34f : -25f) / 32f;
            button.transform.localPosition = position;
        }
        // Jump: east/south. SeaSkill and SkillRoutine: west/north.
        // ChikyuSkill uses the opposite button pair from SkillRoutine.
        if (routine && (tvNumber is 8 or 9)) swap = !swap;
        icons = swap ? swapped : normal;
        UpdateButton(screen.sprite);
    }

    private void LateUpdate()
    {
        // Read the actual Animator frame, including pauses and skipped frames.
        if (screen.sprite != lastFrame) UpdateButton(screen.sprite);
    }

    private void UpdateButton(Sprite frame)
    {
        lastFrame = frame;
        HideHints();
        HideKeyboard();
        if (button) button.enabled = false;
        if (!frame || tvNumber is 5 or 10) return;

        // Aseprite names each sprite Frame_0 ... Frame_19.
        string name = frame.name;
        if (!int.TryParse(name.AsSpan(name.LastIndexOf('_') + 1), out int index)) return;

        // The two new clips stop tapping the activation key at different frames.
        bool odd = (index & 1) != 0;
        bool pressed = tvNumber switch
        {
            1 => !odd,
            2 => PublicStaticStatus.UseSkillRoutine ? !odd : odd,
            4 => index < 6 && odd,
            6 => index < 4 && odd,
            // TV08 and TV09 animate the demonstration, but the button stays released.
            8 or 9 => false,
            _ => false
        };
        if (KeyboardHints.Active)
        {
            ShowKeyboard(index, pressed);
            return;
        }
        if (!button || (tvNumber == 2 && index >= 8)) return;
        if (decideHint)
        {
            // The key that opens the skill also closes it.
            if (!InputManager.Instance || InputManager.Instance.actions == null)
            {
                lastFrame = null;
                button.enabled = false;
                return;
            }
            var keys = ChikyuSkillTable.GetHintKeys();
            icons = keys.cancelIsTriangle ? normal : swapped;
            decideHint.sprite = keys.decideIsCircle
                ? (IsDecideDown(index) ? circleDown : circle)
                : (IsDecideDown(index) ? crossDown : cross);
            cancelHint.sprite = keys.cancelIsTriangle ? triangle : square;
        }
        button.sprite = icons[pressed ? 1 : 0];
        button.enabled = true;
        if (!decideHint) return;

        // The right-hand hints flash in with the skill menu, then disappear
        // before the result animation. The lower key stays released.
        bool visible = index is 1 or 3 || (index >= (tvNumber == 4 ? 5 : 4) && index <= 12);
        decideHint.enabled = cancelHint.enabled = visible;
    }

    private bool IsDecideDown(int index) =>
        tvNumber == 4 ? index is 7 or 9 or 10 or 11 : index is 8 or 12;
}
