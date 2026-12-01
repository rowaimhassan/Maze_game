using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    public int coins = 0; // Ye Inspector mein live show hoga!

    public void AddCoin(int amount)
    {
        coins += amount;
        Debug.Log("Coins Collected: " + coins);
    }
}