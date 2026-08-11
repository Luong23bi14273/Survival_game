using UnityEngine;
using UnityEngine.UI;
using Pathfinding; 
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 50f;
    private float currentHealth;
    [SerializeField] private Slider healthSlider;

    [Header("Flash Settings")]
    public float flashDuration = 0.1f;

    [Header("Death Effect Settings")]
    public GameObject deathLightPrefab;
    public float deathLightDuration = 1.0f;

    [Header("Combat Settings")]
    public float collisionDamage = 10f;
    public float knockbackForce = 3f;
    public float knockbackDuration = 0.15f;

    [Header("AI Detection")]
    [SerializeField] private float detectionRange = 5f; 
    [SerializeField] private float loseTargetDelay = 3f; 

    private Transform playerTarget;
    private AIPath aiPath; 
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer; 
    private bool isChasing = false; 
    private float loseTimer = 0f;
    private bool isKnockedBack = false;

    void Start()
    {
        currentHealth = maxHealth;
        aiPath = GetComponent<AIPath>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj == null) playerObj = GameObject.Find("Player");
        if (playerObj != null) playerTarget = playerObj.transform;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        if (playerTarget == null || aiPath == null || isKnockedBack) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        if (distanceToPlayer <= detectionRange) { isChasing = true; loseTimer = loseTargetDelay; }
        else if (isChasing) { loseTimer -= Time.deltaTime; if (loseTimer <= 0f) isChasing = false; }

        aiPath.canMove = isChasing;
        if (isChasing && aiPath.desiredVelocity.x != 0)
        {
            float directionX = aiPath.desiredVelocity.x > 0 ? 1f : -1f;
            transform.localScale = new Vector3(directionX * Mathf.Abs(transform.localScale.y), transform.localScale.y, transform.localScale.z);
        }
        HandleLowHealthVisuals();
    }

    public void StartFlash() => StartCoroutine(FlashRoutine());

    private IEnumerator FlashRoutine()
    {
        if (spriteRenderer == null) yield break;
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (healthSlider != null) healthSlider.value = currentHealth;
        StartFlash();
        if (currentHealth <= 0) Die();
    }

    private void HandleLowHealthVisuals()
    {
        if (spriteRenderer == null) return;
        float healthPercent = currentHealth / maxHealth;
        if (healthPercent < 1f)
        {
            float flashSpeed = Mathf.Lerp(15f, 2f, healthPercent); 
            float pingPong = Mathf.PingPong(Time.time * flashSpeed, 1f);
            spriteRenderer.color = Color.Lerp(Color.white, Color.red, (1f - healthPercent) * pingPong);
        }
        else spriteRenderer.color = Color.white;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(collisionDamage, transform.position);
                Vector2 knockbackDirection = ((Vector2)transform.position - (Vector2)collision.transform.position).normalized;
                StartCoroutine(EnemyKnockback(knockbackDirection));
            }
        }
    }

    private IEnumerator EnemyKnockback(Vector2 direction)
    {
        isKnockedBack = true;
        if (aiPath != null) { aiPath.canMove = false; aiPath.SetPath(null); }
        if (rb != null)
        {
            rb.linearVelocity = direction * knockbackForce;
            yield return new WaitForSeconds(knockbackDuration);
            rb.linearVelocity = Vector2.zero;
        }
        isKnockedBack = false;
    }

    private void Die()
    {
        if (deathLightPrefab != null)
        {
            GameObject effect = Instantiate(deathLightPrefab, transform.position, Quaternion.identity);
            Destroy(effect, deathLightDuration);
        }
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}