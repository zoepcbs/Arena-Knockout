
using UnityEngine.SceneManagement;
using UnityEngine;

// OpenAI Credit
public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int startingAttempts = 3;
    public float survivalTime = 30f;

    [Header("Enemy Settings")]
    public int totalEnemies = 10;

    private int currentAttempts;
    private int coinsCollected = 0;
    private int enemiesRemaining;
    private float timeRemaining;

    public bool isPlaying = true;

    [Header("Levels")]
    public int levelNumber = 1;
    public string nextSceneName;              // "Level2", "Level3", or empty on Level 3
    public string firstSceneName = "Level1";
    public float sceneLoadDelay = 2f;

    void Start()
    {
        if (levelNumber == 1 || GameSession.attempts <= 0)
            GameSession.attempts = startingAttempts;

        currentAttempts = GameSession.attempts;
        timeRemaining = survivalTime;
        enemiesRemaining = totalEnemies;
        coinsCollected = 0;
        isPlaying = true;

        if (GameplayHudBuilder.Instance != null)
        {
            GameplayHudBuilder.Instance.SetTimerRunning(false); // Let GameManager drive timeRemaining
        }

        UpdateUI();
    }

    void Update()
    {
        if (!isPlaying)
            return;

        timeRemaining -= Time.deltaTime;

        if (GameplayHudBuilder.Instance != null)
        {
            GameplayHudBuilder.Instance.SetTimer(Mathf.Max(0f, timeRemaining), false);
        }

        if (timeRemaining <= 0f)
        {
            WinGame();
        }
    }

    public void CollectCoin()
    {
        if (!isPlaying)
            return;

        coinsCollected++;
        UpdateUI();
    }

    public void EnemyEliminated()
    {
        if (!isPlaying)
            return;

        enemiesRemaining =
            Mathf.Max(0, enemiesRemaining - 1);

        UpdateUI();

        if (enemiesRemaining == 0)
        {
            WinGame();
        }
    }

    public void LoseAttempt()
    {
        if (!isPlaying)
            return;

        currentAttempts--;
        GameSession.attempts = currentAttempts;
        UpdateUI();

        if (currentAttempts <= 0)
        {
            LoseGame();
        }
    }

    void UpdateUI()
    {
        if (GameplayHudBuilder.Instance == null)
            return;

        GameplayHudBuilder.Instance.SetLevel(levelNumber);
        GameplayHudBuilder.Instance.SetAttempts(currentAttempts);
        GameplayHudBuilder.Instance.SetCoins(coinsCollected, coinsCollected);
        GameplayHudBuilder.Instance.SetEnemiesRemaining(enemiesRemaining);
        GameplayHudBuilder.Instance.SetTimer(Mathf.Max(0f, timeRemaining), false);
    }

    public void WinGame()
    {
        if (!isPlaying) return;
        isPlaying = false;

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Invoke(nameof(LoadFirstLevel), sceneLoadDelay + 2f);
        }
        else
        {
            Invoke(nameof(LoadNextLevel), sceneLoadDelay);
        }
    }

    public void LoseGame()
    {
        if (!isPlaying) return;
        isPlaying = false;

        GameSession.attempts = 0;
        Invoke(nameof(LoadFirstLevel), sceneLoadDelay);
    }

    void LoadNextLevel() { SceneManager.LoadScene(nextSceneName); }
    void LoadFirstLevel() { SceneManager.LoadScene(firstSceneName); }
}