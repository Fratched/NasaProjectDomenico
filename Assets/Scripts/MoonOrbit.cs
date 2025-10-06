using UnityEngine;

public class MoonOrbit : MonoBehaviour
{
    
    public float rotationSpeed = 10f; // degrees per second

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
