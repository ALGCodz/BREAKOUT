    using TMPro;
using Unity.Hierarchy;
using UnityEngine;

public class BouncyBall : MonoBehaviour
{
    [Header("Game Variables")]
    public int score = 0;
    public int lives = 5;
    public bool isPlaying = true;
    public int planetsCount = 48;

    public GameObject Bat;
    public GameObject[] Planets;

    [Header("UI Variables")]
    public TextMeshProUGUI Score_Text;
    public GameObject[] LivesImages;
    public GameObject GameOverPanel;
    public GameObject GameWinPanel;
    public TextMeshProUGUI FinalScoreText;


    [Header ("Ball Variables")]
    private float minY = -5.5f;
    public float maxVelocity = 9f;
    private float spinDirection = 0.5f;

    public float speed = 5f;
    public ParticleSystem hitParticles;
   
    Rigidbody2D rb;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameOverPanel.SetActive(false);
        
        rb = GetComponent<Rigidbody2D>();
        TrailRenderer trail = GetComponent<TrailRenderer>();
        trail.Clear();

        float launchAngle = UnityEngine.Random.Range(-20f, 20f); // degrees
        Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) *
        Vector3.up;
        rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        if (lives > 0) {

            rb.linearVelocity = rb.linearVelocity.normalized * speed;

            if (transform.position.y < minY)
            {
                transform.position = Vector3.zero;
                rb.linearVelocity = Vector3.zero;
                TrailRenderer trail = GetComponent<TrailRenderer>();
                trail.Clear();

                DecreaseLives();

            }
            if (rb.linearVelocity.magnitude > maxVelocity)
            {
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxVelocity);
            }

            //spins the ball as it travels
            transform.Rotate(0, 0, spinDirection);
            UpdateUI();
        }
        else
        {
            EndGame();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            //if the meteor hits a planet, breaks it
            Destroy(collision.gameObject);
            //summons hit particles
            ContactPoint2D contact = collision.GetContact(0);
            ParticleSystem ps = Instantiate(hitParticles, contact.point,
            Quaternion.identity);
            ps.Play();

            
            //increases the score and decreases the count for the number of planets
            IncreaseScore();
            planetsCount--;
        }
       

            
        
        //when the ball collides with any object, it reverses the direction of the spin
        spinDirection = -spinDirection;
        
    }

    private void IncreaseScore()
    {
        score += 10;

        if (planetsCount ==0)
        {
            GameWin();
        }
    }

    private void DecreaseLives()
    {
        //subtracts from lives and deletes the top image in the list from lives
        lives--;
        LivesImages[lives].SetActive(false);

        if (lives <= 0)
        {
            EndGame();
        }
    }

    private void UpdateUI()
    {
        //updates score text
        Score_Text.text = "Score: " + score;
    }

    private void EndGame()
    {
        //Destroys the Ball
        Destroy(gameObject);

        //Destroys the Other Game Objects in the Scene
        Destroy(Bat);
        
        //Shows the End of Game Screen
        Time.timeScale = 0;
        GameOverPanel.SetActive(true);

        //Updates the final score text
        FinalScoreText.text = "Your final score was: " + score;
    }

    private void GameWin()
    {
        //Destroys the Ball
        Destroy(gameObject);

        //Destroys the Other Game Objects in the Scene
        Destroy(Bat);

        //Shows the End of Game Screen
        Time.timeScale = 0;
        GameOverPanel.SetActive(true);
        
        //Dont need to set final score text, as game win will only occur if the score is equal to 360
    }

    
}
