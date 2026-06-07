using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Hassasiyet Ayarı")]
    public float mouseSensitivity = 200f;

    [Header("Kamera Bağlantısı")]
    public Transform playerBody;

    private float xRotation = 0f; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        float cachedSens = PlayerPrefs.GetFloat("MouseSensitivity", 200f);
        if (cachedSens < 50f)
        {
            cachedSens = 200f;
        }
        mouseSensitivity = cachedSens;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); 

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}