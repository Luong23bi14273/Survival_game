using UnityEngine;

public class MovingTrap : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Khoảng cách di chuyển lên xuống so với vị trí ban đầu")]
    public float distance = 3f;
    [Tooltip("Tốc độ di chuyển")]
    public float speed = 2f;

    [Header("Damage Settings")]
    public float damage = 10f;
    public float knockbackForce = 5f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Di chuyển lên xuống theo trục Y
        float movement = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + new Vector3(0, movement, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                // Gây sát thương và đẩy lùi người chơi
                // Hướng đẩy lùi dựa trên vị trí bẫy so với người chơi
                Vector2 knockbackDirection = ((Vector2)collision.transform.position - (Vector2)transform.position).normalized;
                
                // Gọi hàm TakeDamage có sẵn trong PlayerHealth
                playerHealth.TakeDamage(damage, transform.position);
            }
        }
    }
}