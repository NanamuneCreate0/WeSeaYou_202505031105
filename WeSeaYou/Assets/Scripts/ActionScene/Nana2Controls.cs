using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

// Own a private copy so neither the shared asset nor other scenes inherit Nana2 bindings.
public sealed class Nana2Controls : MonoBehaviour
{
    internal static PlayerInputActions Actions { get; private set; }
    private ActionModeChanger modes;
    private InputAction cancel;
    private ButtonControl consumed;
    private CanvasGroup toast;
    private TextMeshProUGUI label;
    private float shownAt;
    private static bool lastKeyboard;

    internal void Initialize(ActionModeChanger changer)
    {
        modes = changer;
        Actions = new PlayerInputActions();
        var p = Actions.Player;
        var ui = Actions.UI_Nana;
        // Keep gamepad binding zero for SwapABXY. Replace legacy keyboard bindings.
        p.SeaSkill.ChangeBinding(1).WithPath("<Keyboard>/space");
        p.ChikyuSkill.ChangeBinding(1).WithPath("<Keyboard>/s");
        p.Jump.ChangeBinding(1).WithPath("<Keyboard>/c");
        p.Move.ChangeBinding(2).Erase();
        p.SeaSkillMove.ChangeBinding(1).Erase();
        ui.Move.ChangeBinding(6).Erase();
        AddArrows(p.Move);
        AddArrows(ui.Move, includeUp: true);
        Bind(p.SkillSelectLeft, "a");
        Bind(p.SkillSelectRight, "d");
        Bind(p.Decide, "z");
        Bind(p.Pause, "tab");
        Bind(p.StageReset, "r");
        cancel = p.Get().AddAction("Cancel", InputActionType.Button, "<Keyboard>/x");
        cancel.performed += CancelSkill;

        // Generic Submit/Cancel also match Enter/Escape. Use explicit gamepad paths here.
        ui.Decide.ChangeBinding(0).WithPath("<Gamepad>/buttonSouth");
        ui.Cancel.ChangeBinding(0).WithPath("<Gamepad>/buttonEast");
        Bind(ui.Decide, "z");
        Bind(ui.Cancel, "x");
        Bind(ui.Pause, "tab");
        Bind(ui.TabLeft, "a");
        Bind(ui.TabRight, "d");
        PublicStaticStatus.SetKeyboardControl(lastKeyboard);
        RouteDevices();
        InputSystem.onDeviceChange += DeviceChanged;
    }

    private static void Bind(InputAction action, string key) => action.AddBinding("<Keyboard>/" + key);

    private static void AddArrows(InputAction action, bool includeUp = false)
    {
        var arrows = action.AddCompositeBinding("2DVector(mode=1)")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow")
            .With("Down", "<Keyboard>/downArrow");
        if (includeUp)
            arrows.With("Up", "<Keyboard>/upArrow");
    }

    private void CancelSkill(InputAction.CallbackContext context)
    {
        if (modes.ActionMode != ActionModeChanger.ActionModeType.Neutral)
            modes.ChangeActionMode(ActionModeChanger.ActionModeType.Neutral, modes.ActionMode);
    }

    private void DeviceChanged(InputDevice device, InputDeviceChange change)
    {
        if (device is Keyboard || device is Gamepad) RouteDevices();
    }

    private void RouteDevices()
    {
        var devices = new System.Collections.Generic.List<InputDevice>();
        if (consumed == null)
            foreach (var device in InputSystem.devices)
                if (lastKeyboard ? device is Keyboard : device is Gamepad)
                    devices.Add(device);
        Actions.devices = devices.ToArray();
    }

    private static ButtonControl SwitchPress()
    {
        foreach (var device in InputSystem.devices)
        {
            if (!lastKeyboard && device is Keyboard keyboard)
            {
                foreach (var key in keyboard.allKeys)
                    if (key.keyCode != Key.UpArrow && key.wasPressedThisFrame) return key;
            }
            if (lastKeyboard && device is Gamepad pad)
                foreach (var control in pad.allControls)
                    if (control is ButtonControl button && button.wasPressedThisFrame)
                        return button;
        }
        return null;
    }

    private void Update()
    {
        // The inactive device cannot trigger gameplay callbacks. Wait for release
        // before routing it, including held movement and reset inputs.
        if (consumed != null)
        {
            if (!consumed.device.added || !consumed.isPressed)
            {
                consumed = null;
                RouteDevices();
            }
        }
        else if (Actions.Player.enabled || Actions.UI_Nana.enabled)
        {
            var press = SwitchPress();
            if (press != null)
            {
                lastKeyboard = press.device is Keyboard;
                consumed = press.isPressed ? press : null;
                RouteDevices();
                PublicStaticStatus.SetKeyboardControl(lastKeyboard);
                ShowToast();
            }
        }

        if (toast && toast.gameObject.activeSelf)
        {
            toast.alpha = 1f - Mathf.SmoothStep(0f, 1f, (Time.unscaledTime - shownAt - 1.1f) / .65f);
            if (toast.alpha <= 0f) toast.gameObject.SetActive(false);
        }
    }

    private void ShowToast()
    {
        if (!toast)
        {
            var root = new GameObject("Input notice", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            toast = root.GetComponent<CanvasGroup>();
            toast.blocksRaycasts = false;
            var bg = new GameObject("Background", typeof(Image)).GetComponent<Image>();
            bg.transform.SetParent(root.transform, false);
            bg.rectTransform.anchorMin = bg.rectTransform.anchorMax = new Vector2(.5f, .83f);
            bg.rectTransform.sizeDelta = new Vector2(810, 86);
            bg.color = new Color(0, 0, 0, .80f);
            bg.raycastTarget = false;
            label = new GameObject("Message", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.transform.SetParent(bg.transform, false);
            label.rectTransform.sizeDelta = new Vector2(780, 80);
            foreach (var font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
                if (font.name == "mushin_R") { label.font = font; break; }
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 42;
            label.raycastTarget = false;
        }
        label.text = lastKeyboard ? "操作がキーボードに切り替わった" : "操作がコントローラーに切り替わった";
        shownAt = Time.unscaledTime;
        toast.alpha = 1;
        toast.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        InputSystem.onDeviceChange -= DeviceChanged;
        if (Actions == null) return;
        cancel.performed -= CancelSkill;
        Actions.Disable();
        Actions.Dispose();
        Actions = null;
        PublicStaticStatus.SetKeyboardControl(false);
    }
}

