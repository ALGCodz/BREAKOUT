using UnityEngine;

public class BouncyBall : MonoBehaviour
{

    public float minY = -5.5f;
    public float maxVelocity = 7f;
    public float spinDirection = 0.5f;
    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < minY)
        {
            transform.position = Vector3.zero;
            rb.linearVelocity = Vector3.zero;
           
        }
        if (rb.linearVelocity.magnitude > maxVelocity)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxVelocity);
        }

        //spins the ball as it travels
        transform.Rotate(0, 0, spinDirection);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Destroy(collision.gameObject);
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, 3f);
        }
        //when the ball collides with any object, it reverses the direction of the spin
        spinDirection = -spinDirection;
    }
}
