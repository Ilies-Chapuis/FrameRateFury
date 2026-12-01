using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;

    void OnEnable()
    {
        GameEvents.PauseChanged += OnPauseChanged;
        GameEvents.GameOver += OnGameOver;
    }

    void OnDisable()
    {
        GameEvents.PauseChanged -= OnPauseChanged;
        GameEvents.GameOver -= OnGameOver;
    }

    void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    private void OnPauseChanged(bool paused)
    {
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    private void OnGameOver(int score)
    {
        finalScoreText.text = $"Score : {score}";
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Appelés par les boutons (On Click)
    public void Resume() => GameEvents.RaisePauseChanged(false);

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}