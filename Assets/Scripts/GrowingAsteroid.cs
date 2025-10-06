using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GrowingAsteroid : MonoBehaviour
{
    public float growAmount = 0.1f;
    public float maxScale = 20f;
    public float speedTowardsEarth = 5f;
    public Transform earth;
    public GameObject gameOverPanel;

    [HideInInspector] public bool reachedMaxSize = false;
    private bool movingToEarth = false;

    private Vector3 startPosition;
    private Vector3 startScale;

    void Start()
    {
        startPosition = transform.position;
        startScale = transform.localScale;
    }

    void Update()
    {
        // Grow asteroid
        if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame && !movingToEarth)
        {
            Vector3 newScale = transform.localScale + Vector3.one * growAmount;

            if (newScale.x <= maxScale)
            {
                transform.localScale = newScale;
                Debug.Log("Asteroid grew to: " + transform.localScale);
            }
            else
            {
                Debug.Log("Max size reached!");
                movingToEarth = true;
                reachedMaxSize = true;
            }
        }

        // Move asteroid toward Earth
        if (movingToEarth && earth != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                earth.position,
                speedTowardsEarth * Time.deltaTime
            );
        }

        // --- Restart with R key ---
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetAsteroid();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Celestial") && collision.gameObject == earth.gameObject)
        {
            Debug.Log("Asteroid impacted Earth!");
            GameOver();
        }
    }

    void GameOver()
    {
        Time.timeScale = 0f; // pause gameplay, not rotation scripts
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    //  This will be called by the Restart button
    public void ResetAsteroid()
    {
        transform.position = startPosition;
        transform.localScale = startScale;
        movingToEarth = false;
        reachedMaxSize = false;
        Time.timeScale = 1f; // unpause game
        Debug.Log("Asteroid reset to original position and size.");
    }
}
