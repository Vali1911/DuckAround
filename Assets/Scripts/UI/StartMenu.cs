using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Wird vom Button aufgerufen
    public void StartGame()
    {
        SceneManager.LoadScene("PlayScene");
    }
}