using UnityEngine;
using System.Collections;

public class ShopItem : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Số lượng xu cần để mua vật thể này")]
    public int cost = 5;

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

    // Thay thế OnMouseDown bằng OnMouseOver để kiểm tra chuột phải
    private void OnMouseOver()
    {
        // 1 là mã số của chuột phải trong Unity
        if (Input.GetMouseButtonDown(1))
        {
            if (Coin.totalCoins >= cost)
            {
                // Đủ xu: Trừ xu và biến mất
                Coin.totalCoins -= cost;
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