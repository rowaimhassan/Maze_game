using UnityEngine;

public class EndPoint : MonoBehaviour
{
    public GameObject winPanel; // Optional: Agar "You Win" UI screen dikhani ho

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Over - You Win!");

            if (winPanel != null)
            {
                winPanel.SetActive(true); // Win screen show kar dega
            }

            Time.timeScale = 0f; // Game ko pause/stop kar dega
        }
    }
}