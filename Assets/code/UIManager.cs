using UnityEngine;
using TMPro;
using System.Reflection; // Bắt buộc phải có để đọc biến private

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI statusText;
    public PlayerHealth player;        
    public LanternController lantern;  

    void Update()
    {
        if (player == null || lantern == null || statusText == null) return;

        // Sử dụng Reflection để lấy giá trị biến private
        float health = GetPrivateField<float>(player, "currentHealth");
        float stamina = GetPrivateField<float>(player, "currentStamina");
        float fuel = GetPrivateField<float>(lantern, "currentFuel");

        // Hiển thị ra màn hình
        statusText.text = $"HP: {(int)health}\n" +
                          $"Lantern: {(int)fuel}\n" +
                          $"Stamina: {(int)stamina}";
    }

    // Hàm hỗ trợ đọc biến private từ class khác
    private T GetPrivateField<T>(object target, string fieldName)
    {
        FieldInfo field = target.GetType().GetField(fieldName, 
            BindingFlags.Instance | BindingFlags.NonPublic);
        
        if (field != null)
            return (T)field.GetValue(target);
        
        return default(T);
    }
}