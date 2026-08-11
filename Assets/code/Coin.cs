using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Giá trị của đồng xu này")]
    public int coinValue = 1;

    // Biến static giúp CoinUIManager có thể đọc dữ liệu mà không cần gắn coin vào script này
    public static int totalCoins = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            totalCoins += coinValue;
            Destroy(gameObject);
        }
    }
}