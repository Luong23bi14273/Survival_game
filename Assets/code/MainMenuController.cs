using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện bắt buộc để chuyển cảnh

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        // Thay "SampleScene" bằng tên chính xác của Scene chơi game của bạn
        SceneManager.LoadScene("SampleScene"); 
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}