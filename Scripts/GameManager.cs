using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int startingLives = 3;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    private int currentLives;
    private int score;
    private bool gameOver = false;

    private void Start()
    {
        Time.timeScale = 1f;

        currentLives = startingLives;
        score = 0;
        gameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();

        Debug.Log("GAME STARTED");
        Debug.Log("LIVES = " + currentLives);
    }

    public void PlayerHit()
    {
        if (gameOver)
            return;

        currentLives--;

        Debug.Log("LIFE LOST!");
        Debug.Log("Remaining Lives = " + currentLives);

        UpdateUI();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    public void AddScore()
    {
        if (gameOver)
            return;

        score++;

        Debug.Log("SCORE = " + score);

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + score;
        }

        if (livesText != null)
        {
            livesText.text = "LIVES: " + currentLives;
        }
    }

    private void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        Debug.Log("================================");
        Debug.Log("GAME OVER!");
        Debug.Log("FINAL SCORE = " + score);
        Debug.Log("================================");

        if (finalScoreText != null)
        {
            finalScoreText.text = "FINAL SCORE: " + score;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // STOP THE GAME
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Debug.Log("RESTART GAME");

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}