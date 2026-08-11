using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTeleport : MonoBehaviour
{
    // Biến này sẽ được script vật phẩm chỉnh sửa từ bên ngoài
    [HideInInspector] public bool canTeleport = false;
    [HideInInspector] public Transform teleportTarget;

    void Update()
    {
        // Khi người chơi bấm phím E và đã mở khóa kỹ năng
        if (canTeleport && teleportTarget != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            transform.position = teleportTarget.position;
        }
    }
}