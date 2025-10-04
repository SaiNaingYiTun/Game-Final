using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame1()
    {
        SceneManager.LoadScene("Game1"); // must match scene name
    }

    public void PlayGame2()
    {
        SceneManager.LoadScene("Game2");
    }

    public void PlayGame3()
    {
        SceneManager.LoadScene("Game3");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game pressed!"); 
        //EditorApplication.ExitPlayMode(); // works only in build
        // works only in build
    }
}
