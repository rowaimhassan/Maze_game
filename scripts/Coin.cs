using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 120f;

    void Update()
    {
        // Coin har frame par smoothly spin karega
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCoins playerCoins = other.GetComponent<PlayerCoins>();

            if (playerCoins != null)
            {
                playerCoins.AddCoin(1);
            }

            Destroy(gameObject); // Collect hote hi coin gayab ho jayega
        }
    }
}