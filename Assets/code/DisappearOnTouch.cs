using UnityEngine;

public class DisappearOnTouch : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đối tượng va chạm có phải là Player không
        if (collision.CompareTag("Player"))
        {
            // Làm cho đối tượng này biến mất
            gameObject.SetActive(false);
            
            // Hoặc nếu bạn muốn xóa hoàn toàn khỏi bộ nhớ thì dùng:
            // Destroy(gameObject);
        }
    }
}