using UnityEngine;

public class BatBehaviour : MonoBehaviour
{

    public float speed = 5;
    public float maxX = 7.5f;

    float movementHoruizontal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
            movementHoruizontal = Input.GetAxis("Horizontal");
            if (movementHoruizontal > 0 && transform.position.x < maxX || (movementHoruizontal < 0 && transform.position.x > -maxX))
            {
                transform.position += Vector3.right * movementHoruizontal * speed * Time.deltaTime;
            }
        
    }
}
