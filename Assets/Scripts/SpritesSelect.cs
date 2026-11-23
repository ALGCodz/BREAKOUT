using UnityEngine;

public class SpritesSelect : MonoBehaviour
{

    public Sprite[] sprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0,0.01f);
    }
}
