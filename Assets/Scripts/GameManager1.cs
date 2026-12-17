// Credit to Claude

using UnityEngine;
using UnityEngine.InputSystem;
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

    [Header("Gameplay SFX")]
    [SerializeField] private AudioClip pushHitSfx;
    [SerializeField] private AudioClip pylonHitSfx;
    [SerializeField] private AudioClip coinSfx;

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip battleMusic;
    [SerializeField] private AudioClip winMusic;
    [SerializeField] private AudioClip loseMusic;

    [Header("Level Title Card (seconds)")]
    [SerializeField] private float titleFadeIn = 0.6f;
    [SerializeField] private float titleHold = 1.0f;
    [SerializeField] private float titleFadeOut = 0.9f;

    public bool IsPaused { get; private set; }
    public bool IsSfxMuted { get; private set; }

    // Win / lose overlay
    private bool showResult;
    private string resultTitle;
    private string resultSubtitle;
    private Color resultColor;
    private GUIStyle resultTitleStyle;
    private GUIStyle resultSubStyle;

    // Level title card
    private bool showLevelTitle;
    private float levelTitleStartTime;
    private string levelTitleText;
    private GUIStyle levelTitleStyle;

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

        // If the music source wasn't assigned, use the first other AudioSource (the "Music" child)
        if (musicSource == null)
        {
            foreach (AudioSource s in GetComponentsInChildren<AudioSource>())
            {
                if (s != sfxSource)
                {
                    musicSource = s;
                    break;
                }
            }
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

    private void Start()
    {
        if (Instance != this) return;
        PlayMusicForActiveScene();
    }

    private void Update()
    {
        if (Instance != this) return;

        // Esc pauses and resumes during a level
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return; // ignore duplicates that are about to be destroyed

        Time.timeScale = 1f;
        IsPaused = false;
        showResult = false;
        showLevelTitle = false;

        if (IsInLevel())
        {
            PlaySfx(levelStartSfx);

            // "LEVEL 1", "LEVEL 2", ... based on the scene's position in the level list
            int levelIndex = System.Array.IndexOf(levelScenes, scene.name);
            if (levelIndex >= 0)
            {
                levelTitleText = "LEVEL " + (levelIndex + 1);
                levelTitleStartTime = Time.unscaledTime;
                showLevelTitle = true;
            }
        }

        PlayMusicForActiveScene();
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

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops Play mode when testing in the Editor
#else
        Application.Quit();
#endif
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

    // --- Win / Lose overlay ---

    public void ShowResult(bool won, string reason)
    {
        showResult = true;
        resultTitle = won ? "YOU WIN!" : "YOU LOSE";
        resultSubtitle = reason;
        resultColor = won ? new Color(0.25f, 1f, 0.35f, 1f) : new Color(1f, 0.25f, 0.25f, 1f);
    }

    // --- Audio ---

    // Mutes or unmutes ALL sound (effects and music)
    public void ToggleSfxMute()
    {
        IsSfxMuted = !IsSfxMuted;

        if (sfxSource != null)
        {
            sfxSource.mute = IsSfxMuted;
        }
        if (musicSource != null)
        {
            musicSource.mute = IsSfxMuted;
        }

        if (!IsSfxMuted)
        {
            PlayClick();
        }
    }

    public void PlayClick() => PlaySfx(buttonClickSfx);
    public void PlayKnockoutSfx() => PlaySfx(knockoutSfx);
    public void PlayPushHitSfx() => PlaySfx(pushHitSfx);
    public void PlayPylonHitSfx() => PlaySfx(pylonHitSfx);
    public void PlayCoinSfx() => PlaySfx(coinSfx);

    public void PlaySfx(AudioClip clip)
    {
        if (!IsSfxMuted && sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // --- Music ---

    public void PlayWinMusic() => PlayMusic(winMusic);
    public void PlayLoseMusic() => PlayMusic(loseMusic);

    private void PlayMusicForActiveScene()
    {
        if (IsInLevel()) PlayMusic(battleMusic);
        else PlayMusic(menuMusic);
    }

    private void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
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

    // --- UI (OnGUI menus) ---

    private bool showInstructionsInMenu;
    private GUIStyle boxStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private GUIStyle tipStyle;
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

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            alignment = TextAnchor.MiddleCenter
        };
        labelStyle.normal.textColor = new Color(0.75f, 0.98f, 1f, 1f);

        tipStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleRight
        };
        SetAllTextColors(tipStyle, new Color(0.75f, 0.98f, 1f, 1f));

        stylesInitialized = true;
    }

    private void OnGUI()
    {
        InitGuiStyles();

        string activeScene = SceneManager.GetActiveScene().name;
        GUI.backgroundColor = Color.white; // Keep custom neon textures true to color

        if (activeScene == mainMenuScene)
        {
            float boxWidth = 520f;
            float boxHeight = showInstructionsInMenu ? 470f : 380f;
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

                string sfxLabel = IsSfxMuted ? "SOUND: OFF" : "SOUND: ON";
                if (GUI.Button(new Rect(btnX, y + 216, btnW, btnH), sfxLabel, buttonStyle))
                {
                    ToggleSfxMute();
                }

                if (GUI.Button(new Rect(btnX, y + 288, btnW, btnH), "QUIT", buttonStyle))
                {
                    QuitGame();
                }
            }
            else
            {
                GUI.Label(
                    new Rect(x + 30, y + 65, boxWidth - 60, 290),
                    "Dodge obstacles and knock opponents out of the arena\n\n" +
                    "OR survive for 60 seconds!\n\n" +
                    "Press SPACE to push enemies back.\n\n" +
                    "Collect coins to become stronger!",
                    labelStyle
                );

                if (GUI.Button(new Rect(x + 55, y + 385, boxWidth - 110, 56), "BACK", buttonStyle))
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

            // ESC hint under the pause button
            GUI.Label(new Rect(Screen.width - 235, 68, 215, 24), "Click here or press ESC", tipStyle);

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

        DrawLevelTitle();
        DrawResultOverlay();
    }

    private void DrawLevelTitle()
    {
        if (!showLevelTitle || !IsInLevel()) return;

        float t = Time.unscaledTime - levelTitleStartTime;
        float total = titleFadeIn + titleHold + titleFadeOut;

        if (t >= total)
        {
            showLevelTitle = false;
            return;
        }

        float alpha;
        if (t < titleFadeIn) alpha = t / titleFadeIn;
        else if (t < titleFadeIn + titleHold) alpha = 1f;
        else alpha = 1f - (t - titleFadeIn - titleHold) / titleFadeOut;

        if (levelTitleStyle == null)
        {
            levelTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        levelTitleStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.2f);

        Rect rect = new Rect(0f, Screen.height * 0.5f - Screen.height * 0.15f, Screen.width, Screen.height * 0.3f);
        Color magenta = new Color(1f, 0.2f, 0.8f, 1f);

        DrawOutlinedLabel(rect, levelTitleText, levelTitleStyle, magenta, alpha);
    }

    private void DrawResultOverlay()
    {
        if (!showResult || !IsInLevel()) return;

        if (resultTitleStyle == null)
        {
            resultTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            resultSubStyle = new GUIStyle(GUI.skin.label)
            {
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
        }

        // Sizes scale with the screen height
        resultTitleStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.15f);
        resultSubStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.04f);

        float cy = Screen.height * 0.5f;

        Rect titleRect = new Rect(0f, cy - Screen.height * 0.17f, Screen.width, Screen.height * 0.2f);
        Rect subRect = new Rect(Screen.width * 0.1f, cy + Screen.height * 0.04f, Screen.width * 0.8f, Screen.height * 0.1f);

        DrawOutlinedLabel(titleRect, resultTitle, resultTitleStyle, resultColor, 1f);
        DrawOutlinedLabel(subRect, resultSubtitle, resultSubStyle, resultColor, 1f);
    }

    private void DrawOutlinedLabel(Rect rect, string text, GUIStyle style, Color color, float alpha)
    {
        // Make the style itself white in every state, then tint with GUI.contentColor
        SetAllTextColors(style, Color.white);

        Color previous = GUI.contentColor;
        float o = Mathf.Max(2f, style.fontSize * 0.04f);

        // Dark outline
        GUI.contentColor = new Color(0f, 0f, 0f, alpha);
        GUI.Label(new Rect(rect.x - o, rect.y, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x + o, rect.y, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x, rect.y - o, rect.width, rect.height), text, style);
        GUI.Label(new Rect(rect.x, rect.y + o, rect.width, rect.height), text, style);

        // Colored text on top
        GUI.contentColor = new Color(color.r, color.g, color.b, alpha);
        GUI.Label(rect, text, style);

        GUI.contentColor = previous;
    }

    private void SetAllTextColors(GUIStyle style, Color c)
    {
        style.normal.textColor = c;
        style.hover.textColor = c;
        style.active.textColor = c;
        style.focused.textColor = c;
        style.onNormal.textColor = c;
        style.onHover.textColor = c;
        style.onActive.textColor = c;
        style.onFocused.textColor = c;
    }
}