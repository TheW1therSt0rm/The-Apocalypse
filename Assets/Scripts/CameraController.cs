using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float sensitivity = 360f;
    private float xRotation = 0f;

    public PlayerController player;
    public Vector3 offset = new(0f, 0.5f, 0f);

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        xRotation = Mathf.Clamp(xRotation - mouseY, -90f, 90f);
        float yRotation = transform.eulerAngles.y + mouseX;

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);

        if (player != null)
        {
            transform.position = player.transform.position + offset;
        }
    }
}