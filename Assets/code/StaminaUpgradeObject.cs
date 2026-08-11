using UnityEngine;
using System.Collections;

public class StaminaShopItem : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Số lượng xu cần để mua vật thể này")]
    public int cost = 5;
    [Tooltip("Lượng Stamina cộng thêm cho người chơi sau khi phá")]
    public float staminaBonus = 20f;

    [Header("References")]
    [Tooltip("Kéo đối tượng Player vào đây")]
    public PlayerHealth player;

    [Header("Visuals")]
    [Tooltip("Màu đỏ khi không đủ xu")]
    public Color errorColor = Color.red;
    public float flashDuration = 0.2f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    // Chỉ dùng chuột phải để tương tác
    private void OnMouseOver()
    {
        // Kiểm tra chuột phải (mã số 1)
        if (Input.GetMouseButtonDown(1))
        {
            if (Coin.totalCoins >= cost)
            {
                // Đủ xu: Trừ xu
                Coin.totalCoins -= cost;

                // Tăng Stamina cho player (Sử dụng hàm mới đã thêm vào PlayerHealth)[cite: 6, 7]
                if (player != null)
                {
                    player.AddStamina(staminaBonus);
                }

                // Biến mất đối tượng[cite: 3, 7]
                Destroy(gameObject);
            }
            else
            {
                // Không đủ xu: Nhấp nháy màu đỏ
                StartCoroutine(FlashError());
            }
        }
    }

    private IEnumerator FlashError()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = errorColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
        }
    }
}