using UnityEngine;

public class Bird : MonoBehaviour
{
    public float jumpForce = 1.5f;
    public Rigidbody2D rb;
    private bool isAlive = false;
    public GameManager gameManager;

    void Update()
    {
        if (isAlive && Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Jump! (Spacebar)");
            JumpFromSensor();
        }

        // Test jump via J toets, om te checken of JumpFromSensor werkt
        if (Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("Test jump triggered via J key");
            JumpFromSensor();
        }
    }

    public void StartFlying()
    {
        isAlive = true;
        rb.gravityScale = 0.4f;
        Debug.Log("Bird started flying, isAlive = true");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isAlive)
        {
            isAlive = false;
            Debug.Log("Bird collided, isAlive = false");
            gameManager.GameOver();
        }
    }

    public void JumpFromSensor()
    {
        if (!isAlive)
        {
            Debug.Log("JumpFromSensor called but bird is NOT alive.");
            return;
        }

        Debug.Log("JumpFromSensor called - jumping now!");
        rb.linearVelocity = Vector2.up * jumpForce;
    }

    public bool IsAlive()
    {
        return isAlive;
    }
}
