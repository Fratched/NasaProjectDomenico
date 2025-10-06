using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;              // Asteroid
    public Transform cameraTransform;     // Actual Camera
    public float distance = 10f;          // Distance from asteroid
    public float rotationSpeed = 20f;     // Orbit speed

    private float currentAngle = 0f;
    private GrowingAsteroid asteroidScript;

    void Start()
    {
        if (target != null)
        {
            asteroidScript = target.GetComponent<GrowingAsteroid>();
        }
    }

    void Update()
    {
        if (target == null || cameraTransform == null)
            return;

        // If asteroid exists and has reached max size, stop orbiting
        if (asteroidScript != null && asteroidScript.reachedMaxSize)
        {
            // Still keep the camera facing the asteroid
            transform.position = target.position;
            cameraTransform.LookAt(target.position);
            return; // <-- stops orbit logic here
        }

        //  Otherwise, continue orbiting
        transform.position = target.position;

        currentAngle += rotationSpeed * Time.deltaTime;
        if (currentAngle > 360f) currentAngle -= 360f;

        Vector3 offset = new Vector3(
            Mathf.Sin(currentAngle * Mathf.Deg2Rad),
            0f,
            Mathf.Cos(currentAngle * Mathf.Deg2Rad)
        ) * distance;

        cameraTransform.position = target.position + offset;
        cameraTransform.LookAt(target.position);
    }
}