using UnityEngine.SceneManagement;
using UnityEngine;

// OpenAI + Claude Credit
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
            WinGame("You survived on the arena for so long!");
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

        if (GameManager1.Instance != null)
            GameManager1.Instance.PlayKnockoutSfx();

        enemiesRemaining =
            Mathf.Max(0, enemiesRemaining - 1);

        UpdateUI();

        if (enemiesRemaining == 0)
        {
            WinGame("You defeated all the enemies!");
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
            LoseGame("You lost all your lives to the sun...");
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

    public void WinGame(string reason = "You defeated all the enemies!")
    {
        if (!isPlaying) return;
        isPlaying = false;

        if (GameManager1.Instance != null)
        {
            GameManager1.Instance.PlayWinMusic();
            GameManager1.Instance.ShowResult(true, reason);
        }

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Invoke(nameof(LoadFirstLevel), sceneLoadDelay + 2f);
        }
        else
        {
            Invoke(nameof(LoadNextLevel), sceneLoadDelay);
        }
    }

    public void LoseGame(string reason = "You lost all your lives to the sun...")
    {
        if (!isPlaying) return;
        isPlaying = false;

        if (GameManager1.Instance != null)
        {
            GameManager1.Instance.PlayLoseMusic();
            GameManager1.Instance.ShowResult(false, reason);
        }

        GameSession.attempts = 0;
        Invoke(nameof(LoadFirstLevel), sceneLoadDelay);
    }

    void LoadNextLevel() { SceneManager.LoadScene(nextSceneName); }
    void LoadFirstLevel() { SceneManager.LoadScene(firstSceneName); }
}