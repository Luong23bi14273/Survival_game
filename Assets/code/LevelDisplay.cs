using UnityEngine;
using TMPro; // Bắt buộc để dùng TextMeshPro
using System.Collections;

public class LevelDisplay : MonoBehaviour
{
    public TextMeshProUGUI textComponent; // Kéo object LevelText vào đây
    public string message = "Màn 1";      // Chỉnh nội dung chữ ở đây
    public float displayTime = 3.0f;      // Chỉnh thời gian ở đây

    void Start()
    {
        StartCoroutine(ShowMessage());
    }

    IEnumerator ShowMessage()
    {
        textComponent.text = message;      // Gán chữ
        textComponent.gameObject.SetActive(true); // Hiện chữ
        yield return new WaitForSeconds(displayTime); // Chờ...
        textComponent.gameObject.SetActive(false); // Tắt chữ
    }
}