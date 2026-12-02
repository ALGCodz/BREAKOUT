using UnityEngine;

public class SpritesSelect : MonoBehaviour
{
    //Direction of the spin, random value between -0.3 and 0.3
    //this is unique to each instance of the object, so that they all spin in different directions
    float randomSpinDir;

    //Array of sprites to choose from, set in the inspector
    public Sprite[] sprites;

 
    void Start()
    {
        //chooses a random sprite from the array of sprites and sets it as the sprite for this instance of the object
        GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)];
        //Set the random spin direction for this instance of the object
        randomSpinDir = Random.Range(-0.3f, 0.3f);
    }


    // Update is called once per frame
    void Update()
    {
        //Rotates the object around the z-axis by the random spin direction
        //Depending on the value of randomSpinDir, the object will spin clockwise or counter-clockwise, and with varying speed
        transform.Rotate(0, 0, randomSpinDir);

    }
}
