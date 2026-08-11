using UnityEngine;
using UnityEngine.SceneManagement;
using System.Reflection; // Cần dùng để đọc biến private

public class PlayerDeathMonitor : MonoBehaviour
{
    private PlayerHealth healthScript;

    void Start()
    {
        healthScript = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (healthScript == null) return;

        // Sử dụng Reflection để kiểm tra biến private 'isDead' trong PlayerHealth
        // Điều này đảm bảo nó đọc đúng trạng thái chết của player mà không cần sửa code gốc
        FieldInfo isDeadField = typeof(PlayerHealth).GetField("isDead", BindingFlags.NonPublic | BindingFlags.Instance);
        
        if (isDeadField != null)
        {
            bool isDead = (bool)isDeadField.GetValue(healthScript);
            if (isDead)
            {
                SceneManager.LoadScene("death");
                this.enabled = false;
            }
        }
    }
}