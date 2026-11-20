using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public Vector2Int size;
    public Vector2 offset;
    public GameObject prefab;


    private void Awake()
    {
        //Generate the grid of prefabs
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                //instantiate a new brick based on the brick prefab
                GameObject newBrick = Instantiate(prefab, transform);
                //set the position of the new brick based on the current index and offset
                newBrick.transform.position = transform.position + new Vector3((float)((size.x-1)*0.5f-1) * offset.x, (float)(j * offset.y), 0);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
