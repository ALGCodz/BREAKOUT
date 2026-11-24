using UnityEngine;
using UnityEngine.Rendering;

public class SpritesSelect : MonoBehaviour
{
    //Direction of the spin, random value between -0.3 and 0.3
    //this is unique to each instance of the object, so that they all spin in different directions
    float randomSpinDir;
    

    public Sprite[] sprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)];
        //Set the random spin direction for this instance of the object
        randomSpinDir = Random.Range(-0.3f, 0.3f);
    }


    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, randomSpinDir);
    }
}
