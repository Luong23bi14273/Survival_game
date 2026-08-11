using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Speed")]
    [Tooltip("Tốc độ bay của viên đạn")]
    public float speed = 10f;

    [Header("Bullet Damage")]
    public float bulletDamage = 15f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Cho đạn bay thẳng về phía trước theo hướng trục X (Right) của viên đạn
            rb.linearVelocity = transform.right * speed; 
            rb.gravityScale = 0f; // Đạn bay thẳng, không bị rơi tuột xuống đất
        }
        
        // Tự động hủy viên đạn sau 3 giây nếu bắn trượt không trúng gì để tránh rác RAM
        Destroy(gameObject, 3f); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Kiểm tra va chạm với kẻ địch (EnemyAI)
        if (collision.CompareTag("Enemy"))
        {
            EnemyAI enemy = collision.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(bulletDamage);
            }
            Destroy(gameObject); // Chạm trúng quái -> Biến mất đạn
        }
        // 2. Kiểm tra va chạm với lồng spawn (EnemySpawner)
        else if (collision.GetComponent<EnemySpawner>() != null)
        {
            EnemySpawner spawner = collision.GetComponent<EnemySpawner>();
            if (spawner != null)
            {
                spawner.TakeDamage(bulletDamage);
            }
            Destroy(gameObject); // Chạm trúng lồng -> Biến mất đạn
        }
        // 3. Kiểm tra va chạm với tường
        else if (collision.CompareTag("Wall") || collision.gameObject.name.Contains("wall"))
        {
            Destroy(gameObject); // Chạm trúng tường -> Biến mất đạn[cite: 10]
        }
    }
}