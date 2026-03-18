using UnityEngine;
using TMPro;

public class GameOverDisplay : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        // The "if" checks if the box is empty first so it doesn't error out!
        if (titleText != null)
            titleText.text = PlayerMovement.gameResult;

        if (scoreText != null)
            scoreText.text = "You collected " + PlayerMovement.finalScore + " coins!";
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}