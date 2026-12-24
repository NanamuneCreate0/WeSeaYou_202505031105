using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    private PlayerInputActions defaultActions;
    public PlayerInputActions actions => Nana2Controls.Actions ?? defaultActions;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        defaultActions = new PlayerInputActions();
    }

    //—á
    /*void OnEnable()
    {
        actions.Player.Enable();
        actions.UI_Nana.Enable();
    }

    void OnDisable()
    {
        if (actions == null) return;
        actions.Player.Disable();
        actions.UI_Nana.Disable();
    }*/
}

//Vector2 move =InputManager.Instance.Actions.Player.Move.ReadValue<Vector2>();//
//InputManager.Instance.Actions.Player.Jump.performed += OnJump;//


