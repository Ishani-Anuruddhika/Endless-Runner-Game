using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel; // assign in Inspector
    [SerializeField] private Button Restart;   // assign in Inspector

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (Restart != null)
            Restart.onClick.AddListener(RestartLevel);
    }

    public void GameOver()
    {
        
        if (gameOverPanel != null && gameOverPanel.activeSelf) return;

        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartLevel()
    {
       
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
