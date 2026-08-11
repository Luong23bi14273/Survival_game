using UnityEngine;
using System.Collections;

public class GunUpgrade : MonoBehaviour
{
    [Header("Settings")]
    public float fireRateReduction = 0.1f; // Tốc độ tăng nghĩa là thời gian hồi giảm
    public int cost = 50;                  // Số coin cần để mở khóa

    [Header("References")]
    public GunController gunController;    // Kéo đối tượng chứa GunController vào đây

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1)) // Chuột phải
        {
            // Kiểm tra coin (Giả sử Coin.totalCoins là biến lưu tiền toàn cục của bạn)
            if (Coin.totalCoins >= cost)
            {
                Coin.totalCoins -= cost;

                if (gunController != null)
                {
                    // Giảm fireRate để súng bắn nhanh hơn
                    // Bạn nên đảm bảo fireRate không bị giảm xuống <= 0
                    gunController.fireRate = Mathf.Max(0.05f, gunController.fireRate - fireRateReduction);
                }

                Destroy(gameObject); // Vật phẩm biến mất
            }
            else
            {
                StartCoroutine(FlashRed());
            }
        }
    }

    IEnumerator FlashRed()
    {
        if (sr != null)
        {
            Color tempColor = sr.color;
            sr.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            sr.color = tempColor;
        }
    }
}