using UnityEngine;
using TMPro; // Sử dụng thư viện TextMeshPro để hiển thị chữ

public class TutorialTrigger : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("Gán đối tượng Text (TextMeshPro) vào đây")]
    public TextMeshProUGUI tutorialText;
    
    [TextArea]
    [Tooltip("Nội dung chữ bạn muốn hiển thị")]
    public string message = "Đây là hướng dẫn cho người chơi.";

    [Header("Timer Settings")]
    [Tooltip("Thời gian chữ tồn tại sau khi người chơi rời khỏi")]
    public float fadeDelay = 2f;

    private float timer = 0f;
    private bool isPlayerInside = false;

    void Start()
    {
        if (tutorialText != null) tutorialText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Khi người chơi không còn đứng trên vật thể, bắt đầu đếm ngược để tắt chữ
        if (!isPlayerInside && tutorialText != null && tutorialText.gameObject.activeSelf)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                tutorialText.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = true;
            if (tutorialText != null)
            {
                tutorialText.text = message;
                tutorialText.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = false;
            // Đặt lại thời gian tồn tại khi người chơi bước ra ngoài
            timer = fadeDelay;
        }
    }
}