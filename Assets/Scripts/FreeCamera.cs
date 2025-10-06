using UnityEngine;
using UnityEngine.InputSystem;

public class AsteroidFreeLookCamera : MonoBehaviour
{
    public Transform asteroid;           // The asteroid to follow
    public Vector3 offset = new Vector3(0, 40, 0); // Camera offset from asteroid
    public float lookSpeed = 100f;

    private Vector3 initialScale;
    private float rotationX;
    private float rotationY;

    void Start()
    {
        initialScale = transform.localScale;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (asteroid == null)
            return;

        // Keep camera at fixed offset relative to asteroid
        transform.position = asteroid.position + offset;

        // Prevent scaling with asteroid
        transform.localScale = initialScale;

        // Free look rotation
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            rotationX += mouseDelta.x * lookSpeed * Time.deltaTime;
            rotationY -= mouseDelta.y * lookSpeed * Time.deltaTime;
            rotationY = Mathf.Clamp(rotationY, -90f, 90f);

            transform.rotation = Quaternion.Euler(rotationY, rotationX, 0);
        }
    }
}
