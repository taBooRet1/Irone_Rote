using UnityEngine;
using UnityEngine.InputSystem;

public class StartPlatformController : MonoBehaviour
{
    public InputAction anyAction;

    private void OnEnable()
    {
        anyAction.Enable();
        anyAction.performed += OnPlayerStart;
    }
    private void OnDisable()
    {
        anyAction.Disable();
        anyAction.performed -= OnPlayerStart;
    }

    private void OnPlayerStart(InputAction.CallbackContext context)
    {
        gameObject.SetActive(false);
    }
}
