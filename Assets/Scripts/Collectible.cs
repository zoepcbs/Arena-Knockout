using UnityEngine;

public class Collectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUp powerUp =
                other.GetComponent<PlayerPowerUp>();

            if (powerUp != null)
            {
                // Grow the player and boost push strength
                powerUp.CollectCoin();

                // Update the HUD coin counter
                GameManager gameManager =
                    FindFirstObjectByType<GameManager>();

                if (gameManager != null)
                    gameManager.CollectCoin();

                Debug.Log("Coin collected! Player upgraded.");
                gameObject.SetActive(false);
            }
        }
    }
}