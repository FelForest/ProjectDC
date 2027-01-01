using System;
using UnityEngine.InputSystem;

public class InputManager : Singleton<InputManager>
{
    private InputAction backAction;

    public event Action OnBackPressed;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this || backAction != null)
        {
            return;
        }

        backAction = new InputAction(
            name: "Back",
            type: InputActionType.Button,
            binding: "<Keyboard>/escape");

        backAction.performed += HandleBack;

        if (isActiveAndEnabled)
        {
            backAction.Enable();
        }
    }

    private void HandleBack(InputAction.CallbackContext context)
    {
        OnBackPressed?.Invoke();
    }

    private void OnEnable()
    {
        backAction?.Enable();
    }

    private void OnDisable()
    {
        backAction?.Disable();
    }

    private void OnDestroy()
    {
        if (backAction == null)
        {
            return;
        }

        backAction.performed -= HandleBack;
        backAction.Dispose();
    }
}
