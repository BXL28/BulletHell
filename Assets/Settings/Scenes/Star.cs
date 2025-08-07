using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Star : MonoBehaviour
{
    [SerializeField] private float padding = 0.5f; // To keep it within screen bounds

    private void Start()
    {
        RespawnInRandomPosition();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Your UFO must have the "Player" tag
        {
            Debug.Log("Star collected by UFO!");
            RespawnInRandomPosition();
            FindAnyObjectByType<ScoreManager>().AddPoint();

        }
    }

    private void RespawnInRandomPosition()
    {
        Camera cam = Camera.main;

        Vector2 min = cam.ViewportToWorldPoint(new Vector2(0, 0));
        Vector2 max = cam.ViewportToWorldPoint(new Vector2(1, 1));

        float randomX = Random.Range(min.x + padding, max.x - padding);
        float randomY = Random.Range(min.y + padding, max.y - padding);

        transform.position = new Vector2(randomX, randomY);
    }
}


