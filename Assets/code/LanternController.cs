using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;

public class LanternController : MonoBehaviour
{
    [Header("Settings")]
    public Light2D lanternLight;
    public float maxFuel = 20f;
    public float rechargeTime = 10f;
    
    [Header("Invisibility Settings")]
    [Tooltip("Chọn layer của các bức tường tàng hình")]
    public LayerMask invisibleWallLayer;

    private float currentFuel;
    private bool isLanternOn = false;

    // Biến cho hiệu ứng nhấp nháy
    private float blinkTimer = 0f;
    private bool isBlinking = false;

    private void Start()
    {
        currentFuel = maxFuel;
        if (lanternLight != null) lanternLight.enabled = false;
        ToggleInvisibleWalls(false);
    }

    private void Update()
    {
        // 1. Logic bật/tắt đèn
        if (Keyboard.current.altKey.wasPressedThisFrame)
        {
            isLanternOn = !isLanternOn;
            if (lanternLight != null) lanternLight.enabled = isLanternOn;
            ToggleInvisibleWalls(isLanternOn);
        }

        // 2. Logic tiêu hao nhiên liệu
        if (isLanternOn)
        {
            currentFuel -= Time.deltaTime;
            
            // Khi nhiên liệu dưới 25%, kích hoạt nhấp nháy đỏ
            if (currentFuel <= (maxFuel * 0.25f))
            {
                HandleBlinking();
            }
            else
            {
                lanternLight.color = Color.white; // Màu bình thường
            }

            if (currentFuel <= 0)
            {
                currentFuel = 0;
                isLanternOn = false;
                lanternLight.enabled = false;
                ToggleInvisibleWalls(false);
            }
        }
        else if (currentFuel < maxFuel)
        {
            // Tự sạc lại khi đèn tắt
            currentFuel += Time.deltaTime * (maxFuel / rechargeTime);
        }
    }

    private void HandleBlinking()
    {
        blinkTimer += Time.deltaTime;
        // Nhấp nháy mỗi 0.2 giây
        if (blinkTimer >= 0.2f)
        {
            isBlinking = !isBlinking;
            lanternLight.color = isBlinking ? Color.red : Color.white;
            blinkTimer = 0f;
        }
    }

    private void ToggleInvisibleWalls(bool show)
    {
        // Sử dụng FindObjectsByType để tìm tường theo Layer đã chọn trong Inspector
        GameObject[] walls = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject wall in walls)
        {
            // Kiểm tra layer của đối tượng có khớp với LayerMask đã thiết lập hay không
            if (((1 << wall.layer) & invisibleWallLayer.value) != 0)
            {
                SpriteRenderer sr = wall.GetComponent<SpriteRenderer>();
                if (sr != null) 
                {
                    sr.enabled = show;
                }
            }
        }
    }
}