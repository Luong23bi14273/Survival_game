using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("Kéo thả vật thể đích (B, C, D...) từ Hierarchy vào ô này")]
    public Transform destination;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem vật thể chạm vào có phải là người chơi hay không
        if (collision.CompareTag("Player"))
        {
            // Kiểm tra xem bạn đã kéo vật thể đích vào Inspector chưa
            if (destination != null)
            {
                // Dịch chuyển người chơi tới vị trí của vật thể đích
                collision.transform.position = destination.position;
                
                Debug.Log("Đã dịch chuyển người chơi tới: " + destination.gameObject.name);
            }
            else
            {
                Debug.LogWarning("Bạn chưa gán vật thể đích (Destination) cho cổng dịch chuyển này!");
            }
        }
    }
}