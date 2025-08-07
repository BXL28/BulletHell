using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using UnityEngine.EventSystems;

public class player : MonoBehaviour
{
    public float moveSpeed=100f;
    public Rigidbody2D rb;
    private Vector2 moveDirection;
    public restart restart;
    public bool alive=true;
    public ScoreManager scoreManager;

    void Start()
    {
        if (restart == null)
        {
            restart = FindAnyObjectByType<restart>();
            if (restart == null)
            {
                Debug.LogError("Restart script is not found in the scene!");
            }
        }
    }




    void Update()
    {   if (alive)
        {
            ProcessInputs();
        }
    }

    void ProcessInputs() {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");



        moveDirection = new Vector2(moveX, moveY);

    
    }

     void FixedUpdate()
    {   if (alive) { 
            Move(); 
        }
        
    }

    void Move()
    {
        rb.linearVelocity = new Vector2((moveDirection.x * moveSpeed), (moveDirection.y * moveSpeed));

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (restart != null && collision.gameObject.CompareTag("Enemy"))
        {
            restart.gameOver();
            alive = false;
            Debug.Log(alive);
            
        }
        else
        {
            Debug.LogError("Restart script reference is missing on Player!");
        }

        
    }
}
