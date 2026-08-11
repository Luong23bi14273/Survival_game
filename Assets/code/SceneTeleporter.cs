using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện bắt buộc để chuyển cảnh

public class SceneTeleporter : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đối tượng va chạm có phải là Player không
        if (collision.CompareTag("Player"))
        {
            // Chuyển sang Scene có tên "maingameplay"
            SceneManager.LoadScene("maingameplay"); 
        }
    }
}