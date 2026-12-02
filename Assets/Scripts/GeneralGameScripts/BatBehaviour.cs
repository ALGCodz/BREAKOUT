using UnityEngine;

public class BatBehaviour : MonoBehaviour
{

    public float speed = 5;
    public float maxX = 7.5f;

    float movementHorizontal;
  
    // Update is called once per frame
    void Update()
    {
        //gets the horizontal input from the player and moves the bat, but only if the bat is within the bounds of the screen
        movementHorizontal = Input.GetAxis("Horizontal");
            if (movementHorizontal > 0 && transform.position.x < maxX || (movementHorizontal < 0 && transform.position.x > -maxX))
            {
                transform.position += Vector3.right * movementHorizontal * speed * Time.deltaTime;
            }
        
    }
}
