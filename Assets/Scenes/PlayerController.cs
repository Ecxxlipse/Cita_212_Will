using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] int health = 3;

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Obstacle"))
        {
            health -= 1;
            Debug.Log("Hit! Health = " + health);
            if (health <= 0)
            {
                Debug.Log("Game Over!");
            }
        }
    }
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotateSpeed = 180f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(moveX, moveY, 0f);
        transform.Translate(move * moveSpeed * Time.deltaTime);

        if (moveX != 0)
        {
            float rotation = moveX * rotateSpeed * Time.deltaTime;
            transform.Rotate(0f, 0f, -rotation);
        }
        
    }
}
