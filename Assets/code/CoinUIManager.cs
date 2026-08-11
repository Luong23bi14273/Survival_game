using UnityEngine;
using TMPro; // Đảm bảo bạn đang sử dụng TextMeshPro

public class CoinUIManager : MonoBehaviour
{
    [Header("UI Reference")]
    [Tooltip("Kéo đối tượng Text (TextMeshPro) hiển thị số coin vào đây")]
    public TextMeshProUGUI coinText;

    void Update()
    {
        if (coinText != null)
        {
            // Hiển thị số coin lấy từ biến static trong Coin.cs
            coinText.text = $"Coin: {Coin.totalCoins}";
        }
    }
}