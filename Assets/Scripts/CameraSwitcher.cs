using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    public Camera[] cameras;
    private int currentIndex = 0;

    void Start()
    {
        // Enable only the first camera
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].enabled = (i == currentIndex);
        }
    }

    void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            // Disable current camera
            cameras[currentIndex].enabled = false;

            // Cycle to next camera
            currentIndex = (currentIndex + 1) % cameras.Length;

            // Enable new camera
            cameras[currentIndex].enabled = true;
        }
    }
}
