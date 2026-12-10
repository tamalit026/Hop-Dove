using UnityEngine;
using UnityEngine.SceneManagement;

//TPFinal - Agustina Mendiri
public class GameManager : Singleton<GameManager>
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private LevelUIManager levelUIManager;

    public GameState CurrentState { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        UpdateGameState(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;

        levelUIManager = FindFirstObjectByType<LevelUIManager>();

        if (levelUIManager != null)
            levelUIManager.HidePanels();

        UpdateGameState(scene);
    }

    private void UpdateGameState(Scene scene)
    {
        if (scene.name == mainMenuSceneName)
            CurrentState = GameState.MainMenu;
        else
            CurrentState = GameState.Playing;
    }

    private bool CanTransitionTo(GameState newState)
    {
        switch (CurrentState)
        {
            case GameState.MainMenu:
                return newState == GameState.Playing;

            case GameState.Playing:
                return newState == GameState.Victory
                    || newState == GameState.Defeat
                    || newState == GameState.MainMenu;

            case GameState.Victory:
            case GameState.Defeat:
                return newState == GameState.Playing
                    || newState == GameState.MainMenu;

            default:
                return false;
        }
    }

    private bool TryChangeState(GameState newState)
    {
        if (!CanTransitionTo(newState))
            return false;

        CurrentState = newState;
        return true;
    }

    public void TriggerVictory()
    {
        if (!TryChangeState(GameState.Victory))
            return;

        Time.timeScale = 0f;

        AudioManager.Instance.PlaySFX(SoundEffect.Victory);

        if (levelUIManager != null)
            levelUIManager.ShowVictory();
    }

    public void TriggerDefeat()
    {
        if (!TryChangeState(GameState.Defeat))
            return;

        Time.timeScale = 0f;

        AudioManager.Instance.PlaySFX(SoundEffect.Defeat);

        if (levelUIManager != null)
            levelUIManager.ShowDefeat();
    }

    public void RestartLevel()
    {
        if (!TryChangeState(GameState.Playing))
            return;

        Time.timeScale = 1f;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        if (!TryChangeState(GameState.MainMenu))
            return;

        Time.timeScale = 1f;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}