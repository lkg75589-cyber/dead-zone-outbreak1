using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameFlowManager : MonoBehaviour
{
    public enum GameState { MainMenu, Playing, Paused, Settings, GameOver, Victory }

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject hudRoot;

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string gameplaySceneName = "Outbreak";

    public GameState State { get; private set; } = GameState.MainMenu;

    private void Start()
    {
        Time.timeScale = 1f;
        SetState(SceneManager.GetActiveScene().name == gameplaySceneName
            ? GameState.Playing
            : GameState.MainMenu);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        if (SceneManager.GetActiveScene().name != gameplaySceneName)
            SceneManager.LoadScene(gameplaySceneName);
        else
            SetState(GameState.Playing);
    }

    public void StartNewGame()
    {
        RunSaveSystem.DeleteStoredRun();
        StartGame();
    }

    public void PauseGame()
    {
        if (State != GameState.Playing) return;
        SetState(GameState.Paused);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        SetState(GameState.Playing);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (SceneManager.GetActiveScene().name != mainMenuSceneName)
            SceneManager.LoadScene(mainMenuSceneName);
        else
            SetState(GameState.MainMenu);
    }

    public void ShowSettings() => SetState(GameState.Settings);

    public void BackFromSettings()
    {
        if (State == GameState.Settings)
            SetState(SceneManager.GetActiveScene().name == gameplaySceneName
                ? GameState.Paused
                : GameState.MainMenu);
    }

    public void ShowGameOver()
    {
        Time.timeScale = 1f;
        SetState(GameState.GameOver);
    }

    public void CompleteMission()
    {
        Time.timeScale = 1f;
        SetState(GameState.Victory);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    private void SetState(GameState next)
    {
        State = next;
        SetPanel(mainMenuPanel, next == GameState.MainMenu);
        SetPanel(settingsPanel, next == GameState.Settings);
        SetPanel(pausePanel, next == GameState.Paused);
        SetPanel(gameOverPanel, next == GameState.GameOver);
        SetPanel(victoryPanel, next == GameState.Victory);
        SetPanel(hudRoot, next == GameState.Playing);
    }

    private static void SetPanel(GameObject panel, bool visible)
    {
        if (panel != null) panel.SetActive(visible);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
