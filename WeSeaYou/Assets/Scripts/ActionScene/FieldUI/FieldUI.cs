using UnityEngine;
using Image = UnityEngine.UI.Image;
using Mode = ActionModeChanger.ActionModeType;
using GameMode = GameModeController_ActionScene.GameMode;

public sealed class FieldUI : MonoBehaviour
{
    private GameModeController_ActionScene controller;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= Attach;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += Attach;
    }

    private static void Attach(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (scene.name != "ActionScene_Nana2") return;
        var stage = FindFirstObjectByType<StageItemDisplayer>();
        var collection = FindFirstObjectByType<CollectionItemDisplayer>();
        if (!stage || !collection || FindFirstObjectByType<FieldUI>()) return;
        var prefab = Resources.Load<GameObject>("FieldUI");
        var hud = Instantiate(prefab, stage.transform.parent, false);
        hud.transform.SetSiblingIndex(stage.transform.GetSiblingIndex());
        stage.gameObject.SetActive(false);
        collection.gameObject.SetActive(false);
    }
    public Image front, back, label, chikyu, sea, combined, bag;
    public Sprite seaFace, mareFace, greySea, greyMare;
    public Sprite[] seaName, mareName, separateSkills, combinedSkills, bagFrames;
    [SerializeField] private Sprite triangle, triangleRed, square, squareRed;
    private Image chikyuButton, seaButton, routineButton;
    [Min(0.01f)] public float frameSeconds = 0.1f;

    private Mode active;
    private bool mare, menu;
    private float skillStart, nameStart = float.NegativeInfinity, bagStart;

    private void Awake()
    {
        chikyuButton = CreateButton(chikyu);
        seaButton = CreateButton(sea);
        routineButton = CreateButton(combined);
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
        if (next != Mode.Neutral)
        {
            mare = next == Mode.ChikyuSkill;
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
        if (bag.sprite == frame) return;
        bag.sprite = frame;
        bag.rectTransform.sizeDelta = frame.rect.size * 3;
    }

    private void Update()
    {
        Refresh();
        if (menu) UpdateBag();
    }

    private void Layout()
    {
        bool routine = PublicStaticStatus.SkillRoutine_Config;
        combined.enabled = routineButton.enabled = routine;
        chikyu.enabled = chikyuButton.enabled = !routine;
        sea.enabled = seaButton.enabled = !routine;
        bag.rectTransform.anchoredPosition = routine ? new Vector2(-9, 126) : new Vector2(-18, 177);
        UpdateButtons();
    }

    private void UpdateButtons()
    {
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
