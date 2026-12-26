using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ChangeWaitScenarioAnim : MonoBehaviour
{
    [SerializeField] private GameObject _waitScenarioKeyUI;
    private Animator _waitScenarioAnimator;

    public string AnimationName = "Wait_Scenario_Input_〇"; // デフォルトのアニメーション名
    private string _currentAnimationName_gamePad;
    void Start()
    {
        _waitScenarioAnimator = _waitScenarioKeyUI.GetComponent<Animator>();
        if (PublicStaticStatus.SwapABXY)
        {
            _currentAnimationName_gamePad = "Wait_Scenario_Input_×";
            InputManager.Instance.actions.UI.AdvanceText.ApplyBindingOverride(2, "<Gamepad>/buttonSouth");
        }
        else
        {
            _currentAnimationName_gamePad = "Wait_Scenario_Input_〇";
            InputManager.Instance.actions.UI.AdvanceText.ApplyBindingOverride(2, "<Gamepad>/buttonEast");
        }
        AnimationName = _currentAnimationName_gamePad;
    }


    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            Debug.Log("Wait_Scenario_Input_Z" + " was pressed.");
            _waitScenarioAnimator.Play("Wait_Scenario_Input_Z");
            AnimationName = "Wait_Scenario_Input_Z";
        }
        else if (WasAnyGamepadButtonPressed())
        {
            Debug.Log(_currentAnimationName_gamePad+ " was pressed.");
            _waitScenarioAnimator.Play(_currentAnimationName_gamePad);
            AnimationName = _currentAnimationName_gamePad;
        }
    }

    private bool WasAnyGamepadButtonPressed()
    {
        if (Gamepad.current == null) return false;

        foreach (var c in Gamepad.current.allControls)
        {
            if (c is ButtonControl b && !b.synthetic && b.wasPressedThisFrame)
                return true; // 見つかった時点で終了
        }

        return false; // 最後まで見つからなかった
    }
}
