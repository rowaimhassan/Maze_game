using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100; // Ye Inspector mein live show hogi!

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health < 0)
        {
            health = 0;
        }

        Debug.Log("Player Hit! Remaining Health: " + health);

        if (health == 0)
        {
            Debug.Log("Game Over - Player Died!");
            
            Time.timeScale = 0f;
        }
    }
}