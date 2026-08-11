using UnityEngine;
using System.Collections;

public class SpeedUpgradeObject : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Số coin cần để nâng cấp")]
    public int cost = 10;
    [Tooltip("Tốc độ tăng thêm cho người chơi")]
    public float speedBonus = 2f;

    [Header("References")]
    public PlayerHealth player;

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    // Sử dụng chuột phải để tương tác
    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1))
        {
            // Kiểm tra số coin từ biến static trong Coin.cs
            if (Coin.totalCoins >= cost)
            {
                // Trừ tiền bằng cách giảm biến static
                Coin.totalCoins -= cost;

                // Tăng tốc độ cho người chơi[cite: 4]
                if (player != null)
                {
                    player.moveSpeed += speedBonus;
                    player.sprintSpeed += speedBonus;
                }

                // Biến mất đối tượng
                Destroy(gameObject);
            }
            else
            {
                // Không đủ tiền: nhấp nháy đỏ[cite: 4]
                StartCoroutine(FlashRed());
            }
        }
    }

    IEnumerator FlashRed()
    {
        if (sr != null)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            sr.color = originalColor;
        }
    }
}