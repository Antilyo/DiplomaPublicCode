using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Налаштування миші")]
    public float mouseSensitivity = 200f;
    public Transform playerBody;          // Посилання на тіло гравця (щоб крутити його вліво/вправо)

    private float xRotation = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (PauseMenu.GameIsPaused || GameOverMenu.IsGameOver) return;

        // Зчитуємо рух миші по осях
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Обчислюємо поворот вгору/вниз (віднімаємо, щоб не було інверсії камери)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Обмежуємо кут

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // Обертаємо камеру вгору/вниз
        playerBody.Rotate(Vector3.up * mouseX); // Обертаємо гравця вліво/вправо
    }
}
