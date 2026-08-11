using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportOnTouch : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra nếu vật thể chạm vào là Player
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene("death");
        }
    }
}