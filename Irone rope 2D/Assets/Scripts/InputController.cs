using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public UnityEvent clickAction;

    public InputAction touchAction;
    public InputAction positionAction;

    [SerializeField] Camera cam;

    public float clickArea;

    [HideInInspector] public bool onTouch;
    [HideInInspector] public Vector3 worldPos;
    [HideInInspector] public Vector2 normalized;

    private void OnEnable()
    {
        // Активуємо Input Actions
        touchAction.Enable();
        positionAction.Enable();

        // Підписуємо методи на події натискання та відпускання
        touchAction.performed += OnTouch;
        touchAction.canceled += OnTouchOff;
    }

    private void OnDisable()
    {
        // Вимикаємо Input Actions і знімаємо підписки
        touchAction.Disable();
        positionAction.Disable();
        touchAction.performed -= OnTouch;
        touchAction.canceled -= OnTouchOff;
    }

    void OnTouch(InputAction.CallbackContext context)
    {
        onTouch = true;

        // Знаходить координати кліку
        Vector2 touchPos = positionAction.ReadValue<Vector2>();

        // Переводить у світові координати
        worldPos = cam.ScreenToWorldPoint(touchPos);

        // Нормалізує координати кліку відносно центру екрана
        Vector2 screenCenter = new Vector2(Screen.width / 2, Screen.height / 2);
        Vector2 offset = screenCenter - touchPos;
        normalized = new Vector2(offset.x / screenCenter.x, offset.y / screenCenter.y);

        clickAction?.Invoke();
    }

    void OnTouchOff(InputAction.CallbackContext context)
    {
        onTouch = false; // Дотик завершено
    }

    private void OnDrawGizmos()
    {
        // Малює коло зони кліку у редакторі
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(worldPos, clickArea);
    }
}
