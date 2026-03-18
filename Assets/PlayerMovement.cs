using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    public int coinsToWin = 8;
    private int coinsCollected = 0;

    // Static variables to "carry" info to the GameOver scene
    public static string gameResult = "";
    public static int finalScore;

    void Update()
    {
        // 1. Movement
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(moveX, 0, moveZ);
        transform.position += move * speed * Time.deltaTime;

        // 2. The Lose Condition (Falling off)
        if (transform.position.x > 6 || transform.position.x < -6 || transform.position.z > 6 || transform.position.z < -6)
        {
            Debug.Log("Game Over! You fell off.");

            finalScore = coinsCollected;
            gameResult = "GAME OVER"; // Set the text for the lose screen

            SceneManager.LoadScene("GameOver");
        }
    }

    // 3. The Coin Collection Logic (Winning)
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            coinsCollected++;
            Destroy(other.gameObject);
            Debug.Log("Coins Collected: " + coinsCollected);

            if (coinsCollected >= coinsToWin)
            {
                Debug.Log("YOU WIN! All coins collected.");

                finalScore = coinsCollected;
                gameResult = "YOU WIN!"; // Set the text for the win screen

                SceneManager.LoadScene("GameOver");
            }
        }
    }
}