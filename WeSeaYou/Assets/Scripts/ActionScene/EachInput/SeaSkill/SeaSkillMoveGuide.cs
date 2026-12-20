using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public sealed class SeaSkillMoveGuide : MonoBehaviour
{
    [SerializeField] private GameObject easy, advanced;
    [SerializeField] private Image leftPad, rightPad, leftR, rightR, downPad, downR;
    [SerializeField] private Sprite leftPadPressed, rightPadPressed, downPadPressed;
    [SerializeField] private Sprite leftRPressed, rightRPressed, downRPressed;

    [SerializeField] private Image cancel;
    [SerializeField] private Sprite triangle, trianglePressed, square, squarePressed;
    private InputAction cancelAction;

    private void OnEnable()
    {
        PublicStaticStatus.ChangeKeyConfig += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        PublicStaticStatus.ChangeKeyConfig -= Refresh;
        if (cancelAction != null) cancelAction.started -= PressCancel;
        cancelAction = null;
        ResetFrames();
    }

    private void Refresh()
    {
        bool simple = PublicStaticStatus.EasyUtyuSkill_Config;
        easy.SetActive(simple);
        advanced.SetActive(!simple);

        var player = InputManager.Instance.actions.Player;
        if (cancelAction != null) cancelAction.started -= PressCancel;
        cancelAction = PublicStaticStatus.SkillRoutine_Config ? player.SkillRoutine : player.SeaSkill;
        cancelAction.started += PressCancel;
        cancel.sprite = cancelAction.bindings[0].effectivePath == "<Gamepad>/buttonNorth" ? triangle : square;
        ResetFrames();
    }

    private void PressCancel(InputAction.CallbackContext context)
    {
        cancel.overrideSprite = cancel.sprite == triangle ? trianglePressed : squarePressed;
    }

    private void Update()
    {
        var player = InputManager.Instance.actions.Player;
        bool simple = PublicStaticStatus.EasyUtyuSkill_Config;
        var action = simple ? player.Move : player.SeaSkillMove;
        Vector2 input = action.ReadValue<Vector2>();
        if (simple && action.activeControl?.name == "leftStick")
            input = Vector2.zero;

        SetFrames(simple, input);
    }

    private void ResetFrames()
    {
        cancel.overrideSprite = null;
        SetFrames(true, Vector2.zero);
        SetFrames(false, Vector2.zero);
    }

    private void SetFrames(bool simple, Vector2 input)
    {
        var left = simple ? leftPad : leftR;
        var right = simple ? rightPad : rightR;
        var down = simple ? downPad : downR;
        left.overrideSprite = input.x < -0.1f ? (simple ? leftPadPressed : leftRPressed) : null;
        right.overrideSprite = input.x > 0.1f ? (simple ? rightPadPressed : rightRPressed) : null;
        down.overrideSprite = input.y < -0.5f ? (simple ? downPadPressed : downRPressed) : null;
    }
}
