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
    private Image cancelKey;

    private float hintStart;

    private void Awake()
    {
        easy.transform.Find("Move").gameObject.SetActive(false);
        advanced.transform.Find("Move").gameObject.SetActive(false);
        foreach (var key in new[] { leftPad, rightPad, downPad, leftR, rightR, downR })
            key.rectTransform.anchoredPosition = Vector2.zero;
    }

    public void PlaceCancel(Vector2 feet)
    {
        ((RectTransform)cancel.transform.parent).anchoredPosition = feet + Vector2.down * 48f;
    }

    public void PlaceKeys(Vector2? center)
    {
        bool simple = PublicStaticStatus.UseEasyUtyuSkill;
        easy.SetActive(center.HasValue && simple);
        advanced.SetActive(center.HasValue && !simple);
        if (center.HasValue)
        {
            var group = (RectTransform)(simple ? easy : advanced).transform;
            group.anchoredPosition = center.Value;
        }
    }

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
        bool simple = PublicStaticStatus.UseEasyUtyuSkill;
        easy.SetActive(simple);
        advanced.SetActive(!simple);

        var player = InputManager.Instance.actions.Player;
        if (cancelAction != null) cancelAction.started -= PressCancel;
        cancelAction = PublicStaticStatus.UseSkillRoutine ? player.SkillRoutine : player.SeaSkill;
        cancelAction.started += PressCancel;
        cancel.sprite = cancelAction.bindings[0].effectivePath == "<Gamepad>/buttonNorth" ? triangle : square;
        cancelKey = KeyboardHints.ConfigureCancel(cancel, cancelKey);
        hintStart = Time.time;
        ResetFrames();
    }

    private void PressCancel(InputAction.CallbackContext context)
    {
        if (KeyboardHints.Active) return;
        cancel.overrideSprite = cancel.sprite == triangle ? trianglePressed : squarePressed;
    }

    private void Update()
    {
        var player = InputManager.Instance.actions.Player;
        bool simple = PublicStaticStatus.UseEasyUtyuSkill;
        var action = simple ? player.Move : player.SeaSkillMove;
        Vector2 input = action.ReadValue<Vector2>();

        bool pulse = (Time.time - hintStart) % 1.5f >= 1f;
        if (KeyboardHints.Active)
            cancelKey.sprite = KeyboardHints.Key(HintKey.X, pulse || KeyboardHints.CancelPressed);
        else cancel.overrideSprite = (pulse || cancelAction.IsPressed()) ? (cancel.sprite == triangle ? trianglePressed : squarePressed) : null;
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
        bool jump = simple && KeyboardHints.Active && InputManager.Instance.actions.Player.Jump.IsPressed();
        bool movingDown = input.y < -0.5f || jump;
        bool movingLeft = input.x < -0.1f;
        bool movingRight = input.x > 0.1f;
        bool idle = !movingDown && !movingLeft && !movingRight;
        float phase = (Time.time - hintStart) % 2f;

        // One shared slot. Show the jump direction on diagonal input.
        left.enabled = idle ? phase < 0.5f : movingLeft && !movingDown;
        right.enabled = idle ? phase >= 0.5f && phase < 1f : movingRight && !movingDown;
        down.enabled = idle ? phase >= 1f : movingDown;
        if (simple && KeyboardHints.Active)
        {
            left.overrideSprite = KeyboardHints.Key(HintKey.Left, movingLeft);
            right.overrideSprite = KeyboardHints.Key(HintKey.Right, movingRight);
            down.overrideSprite = KeyboardHints.Key(jump ? HintKey.C : HintKey.Down, movingDown);
            return;
        }
        left.overrideSprite = movingLeft ? (simple ? leftPadPressed : leftRPressed) : null;
        right.overrideSprite = movingRight ? (simple ? rightPadPressed : rightRPressed) : null;
        down.overrideSprite = movingDown ? (simple ? downPadPressed : downRPressed) : null;
    }
}
