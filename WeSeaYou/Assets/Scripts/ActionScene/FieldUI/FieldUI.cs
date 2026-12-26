using UnityEngine;
using Image = UnityEngine.UI.Image;
using Mode = ActionModeChanger.ActionModeType;
using GameMode = GameModeController_ActionScene.GameMode;

// InputManager creates the bindings in Awake before this HUD reads them.
[DefaultExecutionOrder(100)]
public sealed class FieldUI : MonoBehaviour
{
    private GameModeController_ActionScene controller;

    public Image front, back, label, chikyu, sea, combined, bag;
    public Sprite seaFace, mareFace, greySea, greyMare;
    public Sprite[] seaName, mareName, separateSkills, combinedSkills, bagFrames;
    [SerializeField] private Sprite triangle, triangleRed, square, squareRed;
    private Image chikyuButton, seaButton, routineButton, tab;
    [Min(0.01f)] public float frameSeconds = 0.1f;

    private Mode active;
    private bool mare, menu;
    private float skillStart, nameStart = float.NegativeInfinity, bagStart;

    private void Awake()
    {
        chikyuButton = CreateButton(chikyu);
        seaButton = CreateButton(sea);
        routineButton = CreateButton(combined);
        tab = KeyboardHints.AddKey(bag, new Vector2(96, 48), 12);
    }

    private static Image CreateButton(Image skill)
    {
        // All skill frames reserve the leftmost 16 pixels for the baked-in glyph.
        Vector2 size = skill.sprite.rect.size;
        skill.type = Image.Type.Filled;
        skill.fillMethod = Image.FillMethod.Horizontal;
        skill.fillOrigin = (int)Image.OriginHorizontal.Right;
        SetSkillFrame(skill, skill.sprite);

        var button = new GameObject("Button", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        button.gameObject.layer = skill.gameObject.layer;
        button.raycastTarget = false;
        var rect = button.rectTransform;
        rect.SetParent(skill.transform, false);
        rect.anchorMin = new Vector2(7f / size.x, 0f);
        rect.anchorMax = new Vector2(15f / size.x, 8f / size.y);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return button;
    }

    private static void SetSkillFrame(Image skill, Sprite frame)
    {
        if (skill.sprite == frame && skill.fillAmount < 1f) return;
        skill.sprite = frame;
        // Filled images measure their width after Unity removes transparent padding.
        Vector4 padding = UnityEngine.Sprites.DataUtility.GetPadding(frame);
        float right = frame.rect.width - padding.z;
        skill.fillAmount = (right - 16f) / (right - padding.x);
    }

    private void OnEnable()
    {
        controller = FindFirstObjectByType<GameModeController_ActionScene>();
        ActionModeChanger.ActionModeChangeEvent += OnSkill;
        if (controller) controller.GameModeChanged += OnGameMode;
        PublicStaticStatus.ChangeKeyConfig += Layout;
        Layout();
        Refresh();
    }

    private void OnDisable()
    {
        ActionModeChanger.ActionModeChangeEvent -= OnSkill;
        PublicStaticStatus.ChangeKeyConfig -= Layout;
        if (controller) controller.GameModeChanged -= OnGameMode;
    }

    private void OnSkill(Mode next, Mode previous)
    {
        active = next;
        skillStart = Time.time;
        // Neutral keeps the last appearance, like ChikyuUtyuSwitcher.
        bool nextMare = next == Mode.ChikyuSkill;
        if (next != Mode.Neutral && nextMare != mare)
        {
            mare = nextMare;
            nameStart = Time.time;
        }
        Refresh();
        UpdateButtons();
    }

    private void OnGameMode(GameMode mode)
    {
        if (!menu && mode == GameMode.Menu)
            bagStart = Time.unscaledTime;
        menu = mode == GameMode.Menu;
        // Keep START above the menu while the field itself stays underneath.
        bag.transform.SetParent(menu ? transform.parent : transform, false);
        UpdateBag();
    }

    private void UpdateBag()
    {
        int index = menu ? Mathf.Min(1 + Mathf.FloorToInt((Time.unscaledTime - bagStart) / 0.1f), bagFrames.Length - 1) : 0;
        Sprite frame = bagFrames[index];
        if (KeyboardHints.Active) tab.sprite = KeyboardHints.Key(HintKey.Tab, menu);
        if (bag.sprite == frame) return;
        bag.sprite = frame;
        bag.SetNativeSize();
        SetBagLabel();
    }

    private void SetBagLabel()
    {
        tab.enabled = KeyboardHints.Active;
        bag.type = tab.enabled ? Image.Type.Filled : Image.Type.Simple;
        bag.fillMethod = Image.FillMethod.Vertical;
        bag.fillOrigin = (int)Image.OriginVertical.Top;
        bag.fillAmount = tab.enabled ? 1f - 12f / bag.sprite.rect.height : 1f;
        if (tab.enabled) tab.sprite = KeyboardHints.Key(HintKey.Tab, menu);
    }

    private void Update()
    {
        Refresh();
        if (menu) UpdateBag();
    }

    private void Layout()
    {
        SetBagLabel();
        bool routine = PublicStaticStatus.UseSkillRoutine;
        combined.enabled = routineButton.enabled = routine;
        chikyu.enabled = chikyuButton.enabled = !routine;
        sea.enabled = seaButton.enabled = !routine;
        bag.rectTransform.anchoredPosition = routine ? new Vector2(-9, 126) : new Vector2(-18, 177);
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool keyboard = KeyboardHints.Active;
        var rect = seaButton.rectTransform;
        rect.anchorMin = new Vector2((keyboard ? -9f : 7f) / sea.sprite.rect.width, 0);
        if (keyboard)
        {
            chikyuButton.sprite = KeyboardHints.Key(HintKey.S, active == Mode.ChikyuSkill);
            seaButton.sprite = KeyboardHints.Key(HintKey.Space, active == Mode.UtyuSkill);
            return;
        }
        var player = InputManager.Instance.actions.Player;
        chikyuButton.sprite = ButtonSprite(player.ChikyuSkill, active == Mode.ChikyuSkill);
        seaButton.sprite = ButtonSprite(player.SeaSkill, active == Mode.UtyuSkill);
        routineButton.sprite = ButtonSprite(player.SkillRoutine, active != Mode.Neutral);
    }

    private Sprite ButtonSprite(UnityEngine.InputSystem.InputAction action, bool running)
    {
        // Binding 0 is the gamepad binding overridden by PublicStaticStatus.SwapABXY.
        bool north = action.bindings[0].effectivePath == "<Gamepad>/buttonNorth";
        if (north) return running ? triangleRed : triangle;
        return running ? squareRed : square;
    }

    private void Refresh()
    {
        front.sprite = mare ? mareFace : seaFace;
        back.sprite = mare ? greySea : greyMare;
        Sprite[] frames = mare ? mareName : seaName;
        float elapsed = (Time.time - nameStart) / frameSeconds;
        label.sprite = frames[(int)Mathf.Min(elapsed, frames.Length - 1)];
        int loop = 1 + Mathf.FloorToInt((Time.time - skillStart) / frameSeconds) % 3;
        int first = active == Mode.ChikyuSkill ? loop : 0;
        int second = active == Mode.UtyuSkill ? 4 + loop : 4;
        SetSkillFrame(chikyu, separateSkills[first]);
        SetSkillFrame(sea, separateSkills[second]);
        SetSkillFrame(combined, combinedSkills[active == Mode.UtyuSkill ? second : first]);
    }
}
