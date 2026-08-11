using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenu : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("maingameplay");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("mainmenu");
    }
}