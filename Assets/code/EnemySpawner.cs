using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    public float spawnInterval = 3f;
    public float detectionRange = 10f;

    [Header("Scaling Settings")]
    public float healthIncrement = 10f;
    public float damageIncrement = 2f;

    private float currentBonusHealth = 0f;
    private float currentBonusDamage = 0f;

    [Header("Spawner Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    private Transform playerTransform;
    private float spawnTimer;
    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance <= detectionRange)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                SpawnEnemy();
                spawnTimer = 0f;
            }
        }
        HandleVisuals(); // Gọi hàm nhấp nháy mỗi khung hình
    }

    void SpawnEnemy()
    {
        if (enemyPrefab != null)
        {
            GameObject enemyObj = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            EnemyAI enemy = enemyObj.GetComponent<EnemyAI>();

            if (enemy != null)
            {
                enemy.maxHealth += currentBonusHealth;
                enemy.collisionDamage += currentBonusDamage;
            }

            currentBonusHealth += healthIncrement;
            currentBonusDamage += damageIncrement;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    private void HandleVisuals()
    {
        if (sr == null) return;
        
        // Tính toán độ nháy đỏ dựa trên phần trăm máu còn lại
        float healthPercent = currentHealth / maxHealth;
        if (healthPercent < 1f)
        {
            float flashSpeed = Mathf.Lerp(10f, 2f, healthPercent);
            float pingPong = Mathf.PingPong(Time.time * flashSpeed, 1f);
            sr.color = Color.Lerp(originalColor, Color.red, (1f - healthPercent) * pingPong);
        }
        else 
        {
            sr.color = originalColor;
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}