using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LEVELGENERATOR : MonoBehaviour
{
    [Header ("Position variables")]
    public Vector2Int size;
    public Vector2 offset;

    [Header("Prefab variables")]
    public GameObject brickPrefab;
    public Gradient gradient;

    private void Awake()
    {
        //Generates the level by instantiating the brick prefab in a grid pattern based on the size and offset variables
        //, and sets the color of each brick based on its position in the grid using a gradient
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                GameObject newBrick = Instantiate(brickPrefab, transform);

                //Sets the position of the new brick based on its position in the grid and the offset variable
                newBrick.transform.localPosition = new Vector3((float)((size.x - 1) * .5f - i) * offset.x, j * offset.y, 0);

                //Sets the color of the new brick based on its position in the grid and the gradient
                newBrick.GetComponent<SpriteRenderer>().color = gradient.Evaluate((float)j / (size.y - 1));
            }
        }
    }

    public void RestartGame()
    {
        //Restarts the game by loading the MainScene and setting the time scale to 1
        Time.timeScale = 1;
        SceneManager.LoadScene("MainScene");
    }

    public void BackToMainMenu()
    {
        //Sends the player back to the start menu
        SceneManager.LoadScene("StartScreen");
    }

}