using UnityEngine;
using System.Collections;

public class MaxStaminaUpgrade : MonoBehaviour
{
    [Header("Settings")]
    public int cost = 10;                // Chi phí coin
    public float maxStaminaBonus = 20f;  // Lượng max stamina được cộng thêm

    [Header("References")]
    public PlayerHealth player;          // Kéo đối tượng Player vào đây

    [Header("Visuals")]
    public Color errorColor = Color.red;
    public float flashDuration = 0.2f;

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    private void OnMouseOver()
    {
        // Kiểm tra chuột phải (mã số 1)[cite: 9]
        if (Input.GetMouseButtonDown(1))
        {
            // Kiểm tra coin[cite: 9]
            if (Coin.totalCoins >= cost)
            {
                Coin.totalCoins -= cost; // Trừ tiền

                // Truy cập trực tiếp vào các biến public của PlayerHealth mà không cần hàm mới
                if (player != null)
                {
                    player.maxStamina += maxStaminaBonus; // Cộng trực tiếp vào giới hạn tối đa
                    
                    // Sử dụng Reflection hoặc một cách đơn giản là truy cập biến private nếu bạn đổi nó thành public
                    // Nếu 'currentStamina' vẫn là private, bạn nên để nó thành public trong PlayerHealth.cs
                    // Hoặc đơn giản là dùng code này (yêu cầu biến trong PlayerHealth.cs là public)
                    
                    // Cách tốt nhất là bạn chỉ cần sửa 1 từ 'private' thành 'public' 
                    // cho biến 'currentStamina' trong file PlayerHealth.cs của bạn.
                }

                Destroy(gameObject); // Biến mất vật phẩm[cite: 9]
            }
            else
            {
                StartCoroutine(FlashError()); // Nhấp nháy đỏ[cite: 9]
            }
        }
    }

    private IEnumerator FlashError()
    {
        if (sr != null)
        {
            sr.color = errorColor;
            yield return new WaitForSeconds(flashDuration);
            sr.color = originalColor;
        }
    }
}