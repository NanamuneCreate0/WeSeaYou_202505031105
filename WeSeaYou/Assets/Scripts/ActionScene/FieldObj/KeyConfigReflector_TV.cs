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
    }

    private void HideHints()
    {
        if (decideHint) decideHint.enabled = cancelHint.enabled = false;
    }

    private void ApplyKeyConfig()
    {
        bool routine = PublicStaticStatus.SkillRoutine_Config;
        bool simple = PublicStaticStatus.EasyUtyuSkill_Config;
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

        if (!button) return;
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
        if (button && screen.sprite != lastFrame) UpdateButton(screen.sprite);
    }

    private void UpdateButton(Sprite frame)
    {
        lastFrame = frame;
        HideHints();
        if (!frame)
        {
            button.enabled = false;
            return;
        }

        // Aseprite names each sprite Frame_0 ... Frame_19.
        string name = frame.name;
        if (!int.TryParse(name.AsSpan(name.LastIndexOf('_') + 1), out int index)
            || (tvNumber == 2 && index >= 8))
        {
            button.enabled = false;
            return;
        }

        // The two new clips stop tapping the activation key at different frames.
        bool odd = (index & 1) != 0;
        bool pressed = tvNumber switch
        {
            1 => !odd,
            2 => PublicStaticStatus.SkillRoutine_Config ? !odd : odd,
            4 => index < 6 && odd,
            6 => index < 4 && odd,
            // TV08 and TV09 animate the demonstration, but the button stays released.
            8 or 9 => false,
            _ => false
        };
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
