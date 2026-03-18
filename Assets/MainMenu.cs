using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // This opens your game level
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        // This closes the game
        Application.Quit();
        Debug.Log("Quit Button Clicked!");
    }
}