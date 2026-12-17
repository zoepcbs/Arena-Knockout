using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager1 : MonoBehaviour
{
    public static GameManager1 Instance { get; private set; }

    [Header("Scenes (Match Build Settings)")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string[] levelScenes = new string[] { "Level1" };

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip buttonClickSfx;
    [SerializeField] private AudioClip pauseSfx;
    [SerializeField] private AudioClip resumeSfx;
    [SerializeField] private AudioClip levelStartSfx;
    [SerializeField] private AudioClip knockoutSfx;

    public bool IsPaused { get; private set; }
    public bool IsSfxMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        IsPaused = false;

        if (IsInLevel())
        {
            PlaySfx(levelStartSfx);
        }
    }

    // --- Navigation ---

    public void PlayGame()
    {
        LoadLevel(0);
    }

    public void LoadLevel(int levelIndex)
    {
        PlayClick();

        if (levelIndex < 0 || levelIndex >= levelScenes.Length)
        {
            Debug.LogWarning($"Invalid level index: {levelIndex}");
            return;
        }

        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(levelScenes[levelIndex]);
    }

    public void RestartLevel()
    {
        PlayClick();
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        PlayClick();
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        PlayClick();
        Application.Quit();
    }

    // --- Pause & Play ---

    public void TogglePause()
    {
        if (!IsInLevel()) return;

        if (IsPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        if (!IsInLevel() || IsPaused) return;

        IsPaused = true;
        Time.timeScale = 0f;
        PlaySfx(pauseSfx);
    }

    public void ResumeGame()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
        PlaySfx(resumeSfx);
    }

    // --- Audio ---

    public void ToggleSfxMute()
    {
        IsSfxMuted = !IsSfxMuted;
        if (sfxSource != null)
        {
            sfxSource.mute = IsSfxMuted;
        }
        if (!IsSfxMuted)
        {
            PlayClick();
        }
    }

    public void PlayClick() => PlaySfx(buttonClickSfx);
    public void PlayKnockoutSfx() => PlaySfx(knockoutSfx);

    public void PlaySfx(AudioClip clip)
    {
        if (!IsSfxMuted && sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public bool IsInLevel()
    {
        string active = SceneManager.GetActiveScene().name;
        for (int i = 0; i < levelScenes.Length; i++)
        {
            if (active == levelScenes[i]) return true;
        }
        return false;
    }

    private bool showInstructionsInMenu;
    private GUIStyle boxStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private Texture2D panelBgTex;
    private Texture2D buttonNormalTex;
    private Texture2D buttonHoverTex;
    private bool stylesInitialized;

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
        if (stylesInitialized) return;

        Color neonCyan = new Color(0.10f, 0.95f, 1f, 1f);
        Color neonMagenta = new Color(1f, 0.20f, 0.80f, 1f);
        Color darkPanel = new Color(0.05f, 0.04f, 0.14f, 0.90f);
        Color darkButton = new Color(0.08f, 0.07f, 0.22f, 0.95f);
        Color hoverButton = new Color(0.14f, 0.14f, 0.36f, 1f);

        panelBgTex = MakeNeonTexture(darkPanel, neonCyan, 3);
        buttonNormalTex = MakeNeonTexture(darkButton, neonMagenta, 2);
        buttonHoverTex = MakeNeonTexture(hoverButton, neonCyan, 3);

        boxStyle = new GUIStyle(GUI.skin.box)
        {
            fontSize = 26,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.UpperCenter,
            padding = new RectOffset(16, 16, 18, 16)
        };
        boxStyle.normal.background = panelBgTex;
        boxStyle.normal.textColor = neonCyan;

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 20,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        buttonStyle.normal.background = buttonNormalTex;
        buttonStyle.normal.textColor = Color.white;
        buttonStyle.hover.background = buttonHoverTex;
        buttonStyle.hover.textColor = neonCyan;
        buttonStyle.active.background = buttonHoverTex;
        buttonStyle.active.textColor = neonMagenta;

        // Inside InitGuiStyles():
        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            alignment = TextAnchor.MiddleCenter
        };
        labelStyle.normal.textColor = new Color(0.75f, 0.98f, 1f, 1f);

        stylesInitialized = true;
    }

    private void OnGUI()
    {
        InitGuiStyles();

        string activeScene = SceneManager.GetActiveScene().name;
        Color prevBg = GUI.backgroundColor;
        GUI.backgroundColor = Color.white; // Keep custom neon textures true to color

        if (activeScene == mainMenuScene)
        {
            float boxWidth = 520f;
            float boxHeight = showInstructionsInMenu ? 410f : 340f;
            float x = (Screen.width - boxWidth) * 0.5f;
            float y = (Screen.height - boxHeight) * 0.5f;

            GUI.Box(new Rect(x, y, boxWidth, boxHeight), "⚡ ARENA KNOCKOUT ⚡", boxStyle);

            if (!showInstructionsInMenu)
            {
                float btnW = boxWidth - 110f;
                float btnH = 58f;
                float btnX = x + 55f;

                if (GUI.Button(new Rect(btnX, y + 72, btnW, btnH), "PLAY", buttonStyle))
                {
                    PlayGame();
                }

                if (GUI.Button(new Rect(btnX, y + 144, btnW, btnH), "INSTRUCTIONS", buttonStyle))
                {
                    PlayClick();
                    showInstructionsInMenu = true;
                }

                string sfxLabel = IsSfxMuted ? "SFX: OFF" : "SFX: ON";
                if (GUI.Button(new Rect(btnX, y + 216, btnW, btnH), sfxLabel, buttonStyle))
                {
                    ToggleSfxMute();
                }
            }
            // Inside OnGUI(), replace the `else` block under `if (!showInstructionsInMenu)` with this:
            else
            {
                GUI.Label(
                    new Rect(x + 30, y + 65, boxWidth - 60, 225),
                    "Move and knock opponents out of the arena.\n\n" +
                    "Press SPACE to push enemies back.\n\n" +
                    "Dodge hazards and rotating obstacles",
                    labelStyle
                );

                if (GUI.Button(new Rect(x + 55, y + 325, boxWidth - 110, 56), "BACK", buttonStyle))
                {
                    PlayClick();
                    showInstructionsInMenu = false;
                }
            }
        }
        else if (IsInLevel())
        {
            GUI.backgroundColor = new Color(0.24f, 0.55f, 0.95f, 0.95f);
            if (GUI.Button(new Rect(Screen.width - 155, 20, 135, 44), IsPaused ? "RESUME" : "PAUSE", buttonStyle))
            {
                TogglePause();
            }

            if (IsPaused)
            {
                float panelW = 380f;
                float panelH = 275f;
                float px = (Screen.width - panelW) * 0.5f;
                float py = (Screen.height - panelH) * 0.5f;

                GUI.backgroundColor = Color.white;
                GUI.Box(new Rect(px, py, panelW, panelH), "PAUSED", boxStyle);

                GUI.backgroundColor = Color.white;
                if (GUI.Button(new Rect(px + 45, py + 65, panelW - 90, 48), "RESUME", buttonStyle))
                {
                    ResumeGame();
                }

                if (GUI.Button(new Rect(px + 45, py + 123, panelW - 90, 48), "RESTART", buttonStyle))
                {
                    RestartLevel();
                }

                if (GUI.Button(new Rect(px + 45, py + 181, panelW - 90, 48), "MAIN MENU", buttonStyle))
                {
                    LoadMainMenu();
                }
            }
        }
    }
}