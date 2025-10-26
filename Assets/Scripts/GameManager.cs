using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    private int score = 0;
    private bool restarting = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        RefreshScoreDisplay();
    }

    void Update()
    {
        if (gameOverPanel != null && gameOverPanel.activeSelf)
        {
            if (Input.GetMouseButtonDown(0)) RestartRun();
        }
    }

    public void GameOver()
    {
        if (gameOverPanel != null && !restarting)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        RefreshScoreDisplay();
    }

    void RefreshScoreDisplay()
    {
        if (scoreText != null) scoreText.text = "Score: " + score.ToString();
    }

    public void RestartRun()
    {
        if (restarting) return;
        restarting = true;
        Time.timeScale = 1f;
        Scene s = SceneManager.GetActiveScene();
        SceneManager.LoadScene(s.name);
        restarting = false;
    }
}
