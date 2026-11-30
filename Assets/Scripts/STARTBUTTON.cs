using UnityEngine;
using UnityEngine.SceneManagement;

public class STARTBUTTON : MonoBehaviour
{
 public void StartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainScene");
        SceneManager.UnloadScene("StartScreen");
    }
     
 }
