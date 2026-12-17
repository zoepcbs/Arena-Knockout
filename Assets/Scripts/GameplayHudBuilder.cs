using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayHudBuilder : MonoBehaviour
{
    public static GameplayHudBuilder Instance { get; private set; }

    [Header("Initial Gameplay Values")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string levelLabelOverride = ""; // Leave empty for "Level" or "Level 1"
    [SerializeField] private int attempts = 3;
    [SerializeField] private int coinsCollected = 0;
    [SerializeField] private int totalCoins = 3;
    [SerializeField] private int enemiesRemaining = 10;
    [SerializeField] private float survivalTimer = 60f;
    [SerializeField] private bool countDownTimer = true;

    [Header("Text Styling")]
    [SerializeField] private int fontSize = 24;
    [SerializeField] private Color textColor = new Color(0.75f, 0.98f, 1f, 1f);
    [SerializeField] private Color accentColor = new Color(1f, 0.20f, 0.80f, 1f);
    [SerializeField] private bool showPanelFrame = true;

    private bool _timerRunning = true;
    private bool _stylesInitialized;
    private GUIStyle _hudTextStyle;
    private GUIStyle _timerTextStyle;
    private GUIStyle _panelBoxStyle;
    private Texture2D _neonPanelTex;
    private Texture2D _neonTimerTex;

    private string _levelDisplay = "Level";
    private string _attemptsDisplay = "Attempts 3";
    private string _coinsDisplay = "Coins Collected 0 / 3";
    private string _enemiesDisplay = "Enemies Remaining 10";
    private string _timerDisplay = "Survive: 60s";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        RefreshAllHud();
    }

    private void Update()
    {
        if (!_timerRunning) return;

        if (countDownTimer)
        {
            survivalTimer = Mathf.Max(0f, survivalTimer - Time.deltaTime);
            UpdateTimerUI();

            if (survivalTimer <= 0f)
            {
                _timerRunning = false;
                // Optional: trigger survival complete event here
            }
        }
        else
        {
            survivalTimer += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    private Texture2D MakeNeonTexture(Color fillColor, Color borderColor, int borderWidth)
    {
        int w = 64;
        int h = 64;
        Texture2D tex = new Texture2D(w, h);
        Color[] pixels = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool isBorder = x < borderWidth || x >= w - borderWidth || y < borderWidth || y >= h - borderWidth;
                pixels[y * w + x] = isBorder ? borderColor : fillColor;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private void InitGuiStyles()
    {
        if (_stylesInitialized) return;

        Color neonCyan = new Color(0.10f, 0.95f, 1f, 1f);
        Color darkPanel = new Color(0.05f, 0.04f, 0.14f, 0.90f);

        // Matches the main menu outer frame (dark fill + cyan border)
        _neonPanelTex = MakeNeonTexture(darkPanel, neonCyan, 3);
        _neonTimerTex = MakeNeonTexture(darkPanel, neonCyan, 2);

        _panelBoxStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = showPanelFrame ? _neonPanelTex : null }
        };

        _hudTextStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontSize,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = false,
            padding = new RectOffset(18, 12, 4, 4)
        };
        _hudTextStyle.normal.textColor = Color.white;

        _timerTextStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontSize,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            padding = new RectOffset(12, 12, 4, 4)
        };
        _timerTextStyle.normal.textColor = new Color(0.75f, 0.98f, 1f, 1f);

        _stylesInitialized = true;
    }

    private void OnGUI()
    {
        if (GameManager1.Instance != null && !GameManager1.Instance.IsInLevel())
            return;

        if (GameManager1.Instance == null && SceneManager.GetActiveScene().name == "MainMenu")
            return;

        InitGuiStyles();

        Color prevBg = GUI.backgroundColor;
        GUI.backgroundColor = Color.white;

        // Single outer cyan-rimmed card on the top-left (like the main menu panel)
        float cardX = 24f;
        float cardY = 24f;
        float cardW = 390f;
        float cardH = 212f;

        if (showPanelFrame)
        {
            GUI.Box(new Rect(cardX, cardY, cardW, cardH), GUIContent.none, _panelBoxStyle);
        }

        float lineH = 44f;
        float startY = cardY + 14f;
        float textX = cardX + 6f;
        float textW = cardW - 12f;

        GUI.Label(new Rect(textX, startY + lineH * 0, textW, lineH), _levelDisplay, _hudTextStyle);
        GUI.Label(new Rect(textX, startY + lineH * 1, textW, lineH), _attemptsDisplay, _hudTextStyle);
        GUI.Label(new Rect(textX, startY + lineH * 2, textW, lineH), _coinsDisplay, _hudTextStyle);
        GUI.Label(new Rect(textX, startY + lineH * 3, textW, lineH), _enemiesDisplay, _hudTextStyle);

        // Bottom-center timer box with matching cyan border
        float timerW = 220f;
        float timerH = 48f;
        float timerX = (Screen.width - timerW) * 0.5f;
        float timerY = Screen.height - timerH - 24f;

        if (showPanelFrame)
        {
            GUI.Box(new Rect(timerX, timerY, timerW, timerH), GUIContent.none, new GUIStyle(GUI.skin.box)
            {
                normal = { background = _neonTimerTex }
            });
        }

        GUI.Label(new Rect(timerX, timerY, timerW, timerH), _timerDisplay, _timerTextStyle);

        GUI.backgroundColor = prevBg;
    }

    private void DrawHudLine(Rect rect, string text)
    {
        if (showPanelFrame)
        {
            GUI.Box(rect, GUIContent.none, _panelBoxStyle);
        }

        GUI.Label(rect, text, _hudTextStyle);
    }

    // --- Public Methods for Gameplay Scripts ---

    public void SetLevel(int newLevel, string customText = null)
    {
        levelNumber = newLevel;
        if (customText != null)
        {
            levelLabelOverride = customText;
        }
        UpdateLevelUI();
    }

    public void SetAttempts(int newAttempts)
    {
        attempts = Mathf.Max(0, newAttempts);
        UpdateAttemptsUI();
    }

    public void SetCoins(int collected, int total)
    {
        coinsCollected = Mathf.Max(0, collected);
        totalCoins = Mathf.Max(0, total);
        UpdateCoinsUI();
    }

    public void CollectCoin(int amount = 1)
    {
        coinsCollected = Mathf.Clamp(coinsCollected + amount, 0, totalCoins);
        UpdateCoinsUI();
    }

    public void SetEnemiesRemaining(int remaining)
    {
        enemiesRemaining = Mathf.Max(0, remaining);
        UpdateEnemiesUI();
    }

    public void EnemyDefeated(int amount = 1)
    {
        enemiesRemaining = Mathf.Max(0, enemiesRemaining - amount);
        UpdateEnemiesUI();
    }

    public void SetTimer(float seconds, bool running = true)
    {
        survivalTimer = Mathf.Max(0f, seconds);
        _timerRunning = running;
        UpdateTimerUI();
    }

    public void SetTimerRunning(bool running)
    {
        _timerRunning = running;
    }

    private void RefreshAllHud()
    {
        UpdateLevelUI();
        UpdateAttemptsUI();
        UpdateCoinsUI();
        UpdateEnemiesUI();
        UpdateTimerUI();
    }

    private void UpdateLevelUI()
    {
        _levelDisplay = string.IsNullOrEmpty(levelLabelOverride)
            ? $"Level {levelNumber}"
            : levelLabelOverride;
    }

    private void UpdateAttemptsUI()
    {
        _attemptsDisplay = $"Attempts {attempts}";
    }

    private void UpdateCoinsUI()
    {
        _coinsDisplay = $"Coins Collected {coinsCollected} / {totalCoins}";
    }

    private void UpdateEnemiesUI()
    {
        _enemiesDisplay = $"Enemies Remaining {enemiesRemaining}";
    }

    private void UpdateTimerUI()
    {
        int secondsDisplay = Mathf.CeilToInt(survivalTimer);
        _timerDisplay = $"Survive: {secondsDisplay}s";
    }
}