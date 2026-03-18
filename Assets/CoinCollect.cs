using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    // This runs when something enters the coin's "trigger" zone
    void OnTriggerEnter(Collider other)
    {
        // Check if the thing that hit the coin has the "Player" tag
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject); // Remove the coin from the game
            Debug.Log("Coin Collected!");
        }
    }
}