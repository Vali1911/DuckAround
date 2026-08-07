using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Referenzen auf UI-Menüs
    public GameObject PauseMenu;
    public GameObject GameOverMenu;

    public GameObject VictoryMenu;

    // Drowned Fox Counter
    public TMP_Text DrownedCounterText;
    public TMP_Text FinalDrownedCounterText;
    public int DrownedFoxCount { get; private set; }

    // Status
    bool isPaused = false;
    bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PauseMenu.SetActive(false);
        GameOverMenu.SetActive(false);
        if (VictoryMenu != null)
            VictoryMenu.SetActive(false);
        Time.timeScale = 1f;

        UpdateDrownedCounterText();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Pause aktivieren
    public void PauseGame()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    // Pause beenden
    public void ResumeGame()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Wird aufgerufen, sobald ein Fox ertrinkt
    public void RegisterFoxDrowned()
    {
        DrownedFoxCount++;
        UpdateDrownedCounterText();
    }

    private void UpdateDrownedCounterText()
    {
        if (DrownedCounterText != null)
        {
            DrownedCounterText.text = $"{DrownedFoxCount}";
        }
    }

    // Game Over
    public void GameOver()
    {
        GameOverMenu.SetActive(true);
        Time.timeScale = 0f;
        isGameOver = true;

        if (FinalDrownedCounterText != null)
        {
            FinalDrownedCounterText.text = $"{DrownedFoxCount}";
        }
    }

    // Restart aktuelle Scene
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Nach Boss Sieg zurück zur PlayScene
    public void LoadPlayScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("PlayScene");
    }

    // Zur StartScene
    public void BackToStart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }
}