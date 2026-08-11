using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    // Biến static để lưu vị trí checkpoint cuối cùng mà người chơi chạm vào
    public static Vector3 lastCheckpointPosition;
    public static bool hasCheckpoint = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            lastCheckpointPosition = transform.position;
            hasCheckpoint = true;
            Debug.Log("Đã lưu vị trí checkpoint tại: " + lastCheckpointPosition);
        }
    }
}