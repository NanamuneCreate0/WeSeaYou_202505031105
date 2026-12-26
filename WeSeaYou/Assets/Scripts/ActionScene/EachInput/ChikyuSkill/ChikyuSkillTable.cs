using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChikyuSkillTable : MonoBehaviour
{
    public List<ChikyuSkillItemData> TableItems = new List<ChikyuSkillItemData>();

    [SerializeField]
    private BlockCreator blockCreater;
    [SerializeField]
    private ActionModeChanger actionModeChanger;
    [SerializeField]
    private Sprite Transparent;

    [SerializeField] private Image preview, decide;
    [SerializeField] private Sprite normal, bomb, propeller, bombPropeller;
    [SerializeField] private Sprite circle, cross, triangle, square;
    [SerializeField] private Sprite circlePressed, crossPressed, trianglePressed, squarePressed;
    [SerializeField] private Sprite leftShoulderPressed, rightShoulderPressed, leftPadPressed, rightPadPressed;
    [SerializeField] private GameObject easyControls;

    [SerializeField] private Image cancel, leftShoulder, rightShoulder;
    [SerializeField] private Image leftPad, rightPad;
    private Image pressed, cancelKey;
    private float releaseTime;

    public void PressDecide() => Press(decide, decide && decide.sprite == circle ? circlePressed : crossPressed);
    public void PressCancel() => Press(cancel, cancel && cancel.sprite == triangle ? trianglePressed : squarePressed);

    public void PressMove(UnityEngine.InputSystem.InputAction.CallbackContext ctx, bool right)
    {
        if (ctx.action != InputManager.Instance.actions.Player.Move)
            Press(right ? rightShoulder : leftShoulder, right ? rightShoulderPressed : leftShoulderPressed);
        else
            Press(right ? rightPad : leftPad, right ? rightPadPressed : leftPadPressed);
    }

    private void Press(Image button, Sprite frame)
    {
        ResetButton();
        if (!button || !button.isActiveAndEnabled) return;
        pressed = button;
        if (KeyboardHints.Active)
        {
            if (button == cancel) cancelKey.sprite = KeyboardHints.Key(HintKey.X, true);
            else button.overrideSprite = KeyboardHints.Key(button == decide ? HintKey.Z :
                button == rightShoulder ? HintKey.D : HintKey.A, true);
        }
        else button.overrideSprite = frame;
        releaseTime = Time.unscaledTime + 0.12f;
    }

    private void Update()
    {
        if (pressed && Time.unscaledTime >= releaseTime) ResetButton();
        if (!decide || !cancel) return;

        var player = InputManager.Instance.actions.Player;
        var exit = ChikyuSkillHand.CancelAction;
        bool pulse = (Time.time - hintStart) % 1.5f >= 1f;
        if (KeyboardHints.Active)
        {
            decide.overrideSprite = KeyboardHints.Key(HintKey.Z, pulse || pressed == decide || player.Decide.IsPressed());
            cancelKey.sprite = KeyboardHints.Key(HintKey.X, pressed == cancel || KeyboardHints.CancelPressed);
            return;
        }
        decide.overrideSprite = pulse || pressed == decide || player.Decide.IsPressed()
            ? (decide.sprite == circle ? circlePressed : crossPressed) : null;
        cancel.overrideSprite = pressed == cancel || exit.IsPressed()
            ? (cancel.sprite == triangle ? trianglePressed : squarePressed) : null;
    }

    private void ResetButton()
    {
        if (pressed) pressed.overrideSprite = null;
        if (KeyboardHints.Active && pressed)
        {
            if (pressed == leftShoulder) pressed.overrideSprite = KeyboardHints.Key(HintKey.A);
            if (pressed == rightShoulder) pressed.overrideSprite = KeyboardHints.Key(HintKey.D);
        }
        pressed = null;
    }

    private float hintStart;

    private void OnEnable()
    {
        PublicStaticStatus.ChangeKeyConfig += RefreshControls;
        if (KeyboardHints.Active) RefreshControls();
    }

    private void OnDisable()
    {
        ResetButton();
        if (decide) decide.overrideSprite = null;
        if (cancel) cancel.overrideSprite = null;
        PublicStaticStatus.ChangeKeyConfig -= RefreshControls;
    }

    internal static (bool decideIsCircle, bool cancelIsTriangle) GetHintKeys()
    {
        var player = InputManager.Instance.actions.Player;
        var exit = ChikyuSkillHand.CancelAction;
        return (player.Decide.bindings[0].effectivePath == "<Gamepad>/buttonEast",
                exit.bindings[0].effectivePath == "<Gamepad>/buttonNorth");
    }

    private void RefreshControls()
    {
        if (!decide) return;
        ResetButton();
        hintStart = Time.time;
        var keys = GetHintKeys();
        decide.sprite = keys.decideIsCircle ? circle : cross;
        cancel.sprite = keys.cancelIsTriangle ? triangle : square;
        decide.overrideSprite = KeyboardHints.Active ? KeyboardHints.Key(HintKey.Z) : null;
        cancel.overrideSprite = null;
        cancelKey = KeyboardHints.ConfigureCancel(cancel, cancelKey);
        leftShoulder.overrideSprite = KeyboardHints.Active ? KeyboardHints.Key(HintKey.A) : null;
        rightShoulder.overrideSprite = KeyboardHints.Active ? KeyboardHints.Key(HintKey.D) : null;
        easyControls.SetActive(PublicStaticStatus.UseEasyChikyuSkill);
    }

    public void ActivationStart()
    {
        TableItems.Clear();
        RefreshControls();
        SetItems();
    }

    public void CatchSubmitItem(ChikyuSkillItemData item)
    {
        //Debug.Log("Catch "+item.name);
        TableItems.Add(item);
        SetItems();
        if (TableItems.Count == 3)//ƒAƒCƒeƒ€3ŒÂ‚È‚ç‡¬
        {
            CatchSubmitDone();
        }
    }
    
    public void CatchSubmitDone()
    {
        actionModeChanger.ChangeActionMode(ActionModeChanger.ActionModeType.Neutral, ActionModeChanger.ActionModeType.ChikyuSkill);

        ChikyuSkillItemData a = TableItems[0];
        ChikyuSkillItemData b = TableItems.Count >= 2 ? TableItems[1] : null;
        ChikyuSkillItemData c = TableItems.Count >= 3 ? TableItems[2] : null;
        blockCreater.CreateBlock(a, b, c);
            
    }

    void SetItems()
    {
        if (preview)
        {
            bool hasBomb = false, hasPropeller = false;
            foreach (var item in TableItems)
            {
                hasBomb |= item.name == "Bomb";
                hasPropeller |= item.name == "Propeller";
            }
            preview.sprite = hasBomb
                ? (hasPropeller ? bombPropeller : bomb)
                : (hasPropeller ? propeller : normal);
            // Keep the preview inside its fixed frame, including taller propeller sprites.
            preview.enabled = TableItems.Count > 0;
            return;
        }

        // Older scenes still use the three ingredient slots.
        for (int i = 0; i < 3; ++i)
        {
            if (TableItems.Count > i)
            {
                transform.GetChild(i).GetComponent<Image>().sprite = TableItems[i].sprite;
            }
            else if (TableItems.Count <= i)
            {
                transform.GetChild(i).GetComponent<Image>().sprite = Transparent;
            }
        }
    }

    
}
