using UnityEngine;
using System.Collections;

public class TeleportUnlocker : MonoBehaviour
{
    [Header("Settings")]
    public int cost = 50;
    public Transform destination; // Kéo OBJ muốn dịch chuyển tới vào đây

    [Header("References")]
    public PlayerTeleport playerTeleportScript; // Kéo Player (đã gắn script phía trên) vào đây

    private SpriteRenderer sr;
    private Color originalColor;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1)) // Chuột phải
        {
            if (Coin.totalCoins >= cost)
            {
                Coin.totalCoins -= cost;

                if (playerTeleportScript != null)
                {
                    playerTeleportScript.canTeleport = true;
                    playerTeleportScript.teleportTarget = destination;
                }

                Destroy(gameObject);
            }
            else
            {
                StartCoroutine(FlashRed());
            }
        }
    }

    IEnumerator FlashRed()
    {
        if (sr != null)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            sr.color = originalColor;
        }
    }
}