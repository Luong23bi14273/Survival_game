using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal; 

public class PlayerHealth : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f; 
    public float sprintSpeed = 8f; 
    private float currentSpeed;

    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Health Regen Settings")]
    public float regenSpeed = 5f;
    public float regenDelay = 3f;
    private float lastDamageTime;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float staminaDrain = 20f;
    private float currentStamina;
    public void AddStamina(float amount)
    
    
{
    // Giả sử currentStamina là biến bạn đang dùng trong PlayerHealth
    // Hãy đảm bảo tên biến trong PlayerHealth của bạn khớp với biến này
    currentStamina += amount;
    if (currentStamina > maxStamina) currentStamina = maxStamina;
}

    [Header("Stamina Regen Settings")]
    public float staminaRegen = 15f;
    public float staminaRegenDelay = 2f;
    private float lastStaminaUsedTime;

    [Header("iFrame & Knockback Settings")]
    public float iframeDuration = 0.2f;
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.15f;
    private bool isInvulnerable = false;
    private bool isKnockedBack = false;

    [Header("Vision Settings")]
    public Light2D playerLight; 
    public float visionRadius = 3f;
    public float visionIntensity = 1f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
        currentSpeed = moveSpeed;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdatePlayerVision();
    }

    void OnValidate()
    {
        UpdatePlayerVision();
    }

    void UpdatePlayerVision()
    {
        if (playerLight != null)
        {
            playerLight.pointLightOuterRadius = visionRadius;
            playerLight.intensity = visionIntensity;
        }
    }

    void FixedUpdate()
    {
        if (isDead || isKnockedBack) return; 

        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY = -1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX = 1f;
        }

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;
        
        // --- LOGIC TỰ ĐỘNG QUAY MẶT ---
        if (moveX > 0) spriteRenderer.flipX = false;
        else if (moveX < 0) spriteRenderer.flipX = true;
        // ------------------------------

        bool isMoving = moveDirection.magnitude > 0;
        bool isHoldingShift = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;

        if (isHoldingShift && isMoving && currentStamina > 0)
        {
            // Sửa cơ chế: sprintSpeed cộng dồn vào moveSpeed
            currentSpeed = moveSpeed + sprintSpeed; 
            currentStamina -= staminaDrain * Time.fixedDeltaTime; 
            if (currentStamina < 0) currentStamina = 0;
            lastStaminaUsedTime = Time.time; 
        }
        else
        {
            currentSpeed = moveSpeed; 
        }

        if (rb != null)
        {
            rb.linearVelocity = moveDirection * currentSpeed;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (Time.time - lastDamageTime >= regenDelay && currentHealth < maxHealth)
        {
            currentHealth += regenSpeed * Time.deltaTime;
            if (currentHealth > maxHealth) currentHealth = maxHealth;
        }

        bool isHoldingShift = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        bool isMoving = rb != null && rb.linearVelocity.magnitude > 0;

        if ((!isHoldingShift || !isMoving) && Time.time - lastStaminaUsedTime >= staminaRegenDelay && currentStamina < maxStamina)
        {
            currentStamina += staminaRegen * Time.deltaTime;
            if (currentStamina > maxStamina) currentStamina = maxStamina;
        }

        HandleVisuals();
    }

    public void TakeDamage(float damage, Vector2 attackerPosition)
    {
        if (isInvulnerable || isDead) return;

        currentHealth -= damage;
        lastDamageTime = Time.time; 

        Vector2 knockbackDirection = ((Vector2)transform.position - attackerPosition).normalized;
        StartCoroutine(KnockbackCoroutine(knockbackDirection));
        StartCoroutine(IframeCoroutine());

        if (currentHealth <= 0) Die();
    }

    private void HandleVisuals()
    {
        if (spriteRenderer == null || isInvulnerable) return;

        float healthPercent = currentHealth / maxHealth;
        float staminaPercent = currentStamina / maxStamina;

        if (healthPercent < 1f)
        {
            float flashSpeed = Mathf.Lerp(15f, 2f, healthPercent); 
            float pingPong = Mathf.PingPong(Time.time * flashSpeed, 1f);
            spriteRenderer.color = Color.Lerp(Color.white, Color.red, (1f - healthPercent) * pingPong);
        }
        else if (staminaPercent <= 0.3f)
        {
            float flashSpeed = (staminaPercent <= 0.1f) ? 20f : 8f;
            float pingPong = Mathf.PingPong(Time.time * flashSpeed, 1f);
            spriteRenderer.color = Color.Lerp(Color.white, Color.yellow, pingPong);
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

    private IEnumerator KnockbackCoroutine(Vector2 direction)
    {
        isKnockedBack = true;
        if (rb != null && !isDead)
        {
            rb.linearVelocity = direction * knockbackForce;
            yield return new WaitForSeconds(knockbackDuration);
            rb.linearVelocity = Vector2.zero;
        }
        isKnockedBack = false;
    }

    private IEnumerator IframeCoroutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;
        while (elapsed < iframeDuration)
        {
            if (isDead) yield break;
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.05f);
            elapsed += 0.05f;
        }
        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (playerLight != null) playerLight.gameObject.SetActive(false);
        Collider2D playerCollider = GetComponent<Collider2D>();
        if (playerCollider != null) playerCollider.enabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        Transform gunTransform = transform.Find("Gun");
        if (gunTransform != null) gunTransform.gameObject.SetActive(false);
    }
}
