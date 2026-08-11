using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;

    [Header("Shooting Settings")]
    [Tooltip("Thời gian giãn cách giữa 2 lần bắn (tính bằng giây)")]
    public float fireRate = 0.5f; // Bạn có thể chỉnh 1 hoặc 2 giây tùy ý ở Inspector!

    private Camera mainCamera;
    private Vector3 originalScale; // Lưu kích thước ban đầu bạn chỉnh ở Inspector
    private float nextFireTime = 0f; // Lưu mốc thời gian được phép bắn phát tiếp theo

    void Start()
    {
        mainCamera = Camera.main;
        // Ghi nhớ kích thước chuẩn (ví dụ 0.23) mà bạn đặt trong Inspector
        originalScale = transform.localScale; 
    }

    void Update()
    {
        // 1. Giữ nguyên tính năng xoay súng theo chuột của bạn
        RotateGunTowardsMouse();

        // 2. Tích hợp tính năng đè chuột bắn liên tục kèm thời gian hồi chiêu (fireRate)
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            
            // Cập nhật mốc thời gian cho phát bắn kế tiếp
            nextFireTime = Time.time + fireRate;
        }
    }

    void RotateGunTowardsMouse()
    {
        if (mainCamera == null) return;

        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 lookDir = mousePosition - transform.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Nhân tỷ lệ lật (1 hoặc -1) với kích thước gốc ban đầu của bạn
        Vector3 currentScale = originalScale;
        if (angle > 90 || angle < -90)
        {
            currentScale.y = -originalScale.y; // Lật ngược nhưng giữ nguyên độ nhỏ
        }
        else
        {
            currentScale.y = originalScale.y;  // Giữ nguyên độ nhỏ chuẩn
        }
        
        transform.localScale = currentScale;
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}