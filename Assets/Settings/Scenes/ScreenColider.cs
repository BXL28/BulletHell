using UnityEngine;

public class ScreenCollider : MonoBehaviour
{
    private Rigidbody2D rb;
    public float initialSpeed = 2f;
    public float accelerationRate = 0.5f; // Speed added per second

    private Vector3 lastlinearVelocity;
    

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        rb.linearVelocity = randomDirection * initialSpeed;
    }

    void Update()
    {
        lastlinearVelocity = rb.linearVelocity;

        // Accelerate in current direction
        Vector2 direction = rb.linearVelocity.normalized;
        float newSpeed = rb.linearVelocity.magnitude + accelerationRate * Time.deltaTime;
        rb.linearVelocity = direction * newSpeed;
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        Vector3 direction = Vector3.Reflect(lastlinearVelocity.normalized, coll.contacts[0].normal);
        rb.linearVelocity = direction * Mathf.Max(currentSpeed, 1f);


    }

    public void BoostSpeed(float amount)
    {
        Vector2 direction = rb.linearVelocity.normalized;
        float newSpeed = rb.linearVelocity.magnitude + amount;
        rb.linearVelocity = direction * newSpeed;

        Debug.Log("Speed boosted to: " + rb.linearVelocity.magnitude);
    }
}

