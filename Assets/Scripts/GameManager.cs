
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

// OpenAI Credit
public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int startingAttempts = 3;
    public float survivalTime = 30f;

    [Header("UI")]
    public TMP_Text attemptsText;
    public TMP_Text statusText;
    public TMP_Text timerText;
    public TMP_Text coinsText;
    public TMP_Text enemiesText;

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
    public TMP_Text levelText;

    void Start()
    {
        if (levelNumber == 1 || GameSession.attempts <= 0)
            GameSession.attempts = startingAttempts;

        currentAttempts = GameSession.attempts;
        timeRemaining = survivalTime;
        enemiesRemaining = totalEnemies;
        coinsCollected = 0;
        isPlaying = true;

        if (statusText != null)
            statusText.text = "";

        UpdateUI();
    }

    void Update()
    {
        if (!isPlaying)
            return;

        timeRemaining -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text =
                "Survive: " +
                Mathf.CeilToInt(
                    Mathf.Max(0f, timeRemaining)
                ) + "s";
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
        if (attemptsText != null)
        {
            attemptsText.text =
                "Attempts: " + currentAttempts;
        }

        if (coinsText != null)
        {
            coinsText.text =
                "Coins Collected: " + coinsCollected;
        }

        if (enemiesText != null)
        {
            enemiesText.text =
                "Enemies Remaining: " + enemiesRemaining;
        }

        if (timerText != null)
        {
            timerText.text =
                "Survive: " +
                Mathf.CeilToInt(timeRemaining) + "s";
        }

        if (levelText != null)
        { 
            levelText.text = "Level " + levelNumber; 
        }
    }

    public void WinGame()
    {
        if (!isPlaying) return;
        isPlaying = false;

        if (string.IsNullOrEmpty(nextSceneName))
        {
            if (statusText != null) statusText.text = "YOU BEAT ALL 3 LEVELS!";
            Invoke(nameof(LoadFirstLevel), sceneLoadDelay + 2f);
        }
        else
        {
            if (statusText != null) statusText.text = "LEVEL COMPLETE!";
            Invoke(nameof(LoadNextLevel), sceneLoadDelay);
        }
    }

    public void LoseGame()
    {
        if (!isPlaying) return;
        isPlaying = false;

        GameSession.attempts = 0;
        if (statusText != null) statusText.text = "GAME OVER - BACK TO LEVEL 1";
        Invoke(nameof(LoadFirstLevel), sceneLoadDelay);
    }

    void LoadNextLevel() { SceneManager.LoadScene(nextSceneName); }
    void LoadFirstLevel() { SceneManager.LoadScene(firstSceneName); }
}