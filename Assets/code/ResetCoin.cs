using UnityEngine;

public class ResetCoin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem vật thể chạm vào là Player
        if (collision.CompareTag("Player"))
        {
            // Đặt lại tổng số xu về 0
            Coin.totalCoins = 0;
            
            // Hủy vật thể này sau khi ăn (hoặc bạn có thể xóa dòng này nếu muốn nó tồn tại mãi)
            Destroy(gameObject);
            
            Debug.Log("Số coin đã bị đặt lại về 0!");
        }
    }
}