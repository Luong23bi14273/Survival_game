using UnityEngine;

public class TeleportTrap : MonoBehaviour
{
    [Header("Movement Settings")]
    public float distance = 3f;
    public float speed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Logic di chuyển lên xuống[cite: 5]
        float movement = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + new Vector3(0, movement, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Kiểm tra xem đã có checkpoint nào được kích hoạt chưa
            if (Checkpoint.hasCheckpoint)
            {
                // Dịch chuyển người chơi về vị trí đã lưu
                collision.transform.position = Checkpoint.lastCheckpointPosition;
                Debug.Log("Dịch chuyển về vị trí checkpoint!");
            }
            else
            {
                Debug.Log("Chưa chạm vào Checkpoint nào!");
            }
        }
    }
}