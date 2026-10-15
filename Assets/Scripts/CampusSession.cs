using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class CampusSession : MonoBehaviour
{
    const string DisplayModePref = "CampusDisplayMode";
    public static CampusSession Instance { get; private set; }
    public FirstPersonExplorer player;
    public bool HasKey { get; private set; }
    public bool Finished { get; private set; }
    public bool Failed { get; private set; }
    public bool Started { get; private set; }
    public bool Paused { get; private set; }
    public FullScreenMode DisplayMode { get; private set; }
    string notice;
    float noticeUntil;
    GUIStyle title, subtitle, small, body, button;
    Texture2D panel;
    bool qaMode;
    bool settingsOpen;
    bool restoreDisplayWhenFocused;
    string displayNotice;
    float displayCheckAt;
    bool displayRetried;
    int fpsFrames, shownFps;
    float fpsSeconds;
    int windowWidth = 1280, windowHeight = 720;

    void Awake()
    {
        Instance = this;
        qaMode = Array.Exists(Environment.GetCommandLineArgs(), x => x == "-campusQA");
        QualitySettings.vSyncCount = 0;
        if (!qaMode) Application.targetFrameRate = 144;
        DisplayMode = (FullScreenMode)PlayerPrefs.GetInt(DisplayModePref, (int)Screen.fullScreenMode);
        if (DisplayMode != FullScreenMode.Windowed && DisplayMode != FullScreenMode.FullScreenWindow &&
            DisplayMode != FullScreenMode.ExclusiveFullScreen) DisplayMode = FullScreenMode.Windowed;
        windowWidth = PlayerPrefs.GetInt("CampusWindowWidth", 1280);
        windowHeight = PlayerPrefs.GetInt("CampusWindowHeight", 720);
        restoreDisplayWhenFocused = !qaMode && PlayerPrefs.HasKey(DisplayModePref);
        player.InputEnabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (qaMode) gameObject.AddComponent<CampusSmokeCheck>();
    }

    public void Begin()
    {
        if (Finished) return;
        Started = true;
        Paused = false;
        settingsOpen = false;
        player.InputEnabled = !qaMode;
        Cursor.lockState = qaMode ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = qaMode;
    }

    void Update()
    {
        if (restoreDisplayWhenFocused && Application.isFocused && Time.unscaledTime > .4f)
        {
            restoreDisplayWhenFocused = false;
            ApplyDisplayMode(DisplayMode, false);
        }
        if (displayCheckAt > 0 && Time.unscaledTime >= displayCheckAt)
        {
            displayCheckAt = 0;
            FullScreenMode actual = Screen.fullScreenMode;
            if (actual != DisplayMode)
            {
                if (DisplayMode == FullScreenMode.ExclusiveFullScreen && !displayRetried && Application.isFocused)
                {
                    displayRetried = true;
                    Resolution desktop = Screen.currentResolution;
                    Screen.SetResolution(desktop.width, desktop.height, DisplayMode);
                    displayCheckAt = Time.unscaledTime + 1f;
                    return;
                }
                DisplayMode = actual;
                PlayerPrefs.SetInt(DisplayModePref, (int)actual);
                PlayerPrefs.Save();
                displayNotice = "Этот режим недоступен: включён другой режим экрана.";
            }
        }
        fpsFrames++;
        fpsSeconds += Time.unscaledDeltaTime;
        if (fpsSeconds >= .5f)
        {
            shownFps = Mathf.RoundToInt(fpsFrames / fpsSeconds);
            fpsFrames = 0; fpsSeconds = 0;
        }
        if (Input.GetKeyDown(KeyCode.Escape) && settingsOpen)
        {
            settingsOpen = false;
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape) && Started && !Finished)
        {
            if (Paused) Begin();
            else { Paused = true; player.InputEnabled = false; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        }
        if (Started && !Paused && !Finished && HasKey && player.transform.position.x > 31.5f &&
            player.transform.position.x < 36.5f && player.transform.position.z < -38.5f) Complete();
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused && Started && !Finished && !qaMode)
        { Paused = true; player.InputEnabled = false; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }

    public void TakeKey() { HasKey = true; Notify("КЛЮЧ ОТ ВЫХОДА  /  Ищите выход в конце восточного крыла."); }
    public void Notify(string message) { notice = message; noticeUntil = Time.time + 5; }
    public void SetDisplayMode(FullScreenMode mode) { ApplyDisplayMode(mode, true); }

    void ApplyDisplayMode(FullScreenMode mode, bool rememberWindow)
    {
        if (mode != FullScreenMode.Windowed && mode != FullScreenMode.FullScreenWindow &&
            mode != FullScreenMode.ExclusiveFullScreen) return;
        if (rememberWindow && Screen.fullScreenMode == FullScreenMode.Windowed && mode != FullScreenMode.Windowed)
        {
            windowWidth = Screen.width; windowHeight = Screen.height;
            PlayerPrefs.SetInt("CampusWindowWidth", windowWidth);
            PlayerPrefs.SetInt("CampusWindowHeight", windowHeight);
        }
        if (mode == FullScreenMode.Windowed)
            Screen.SetResolution(windowWidth, windowHeight, mode);
        else
        {
            Resolution desktop = Screen.currentResolution;
            Screen.SetResolution(desktop.width, desktop.height, mode);
        }
        DisplayMode = mode;
        displayRetried = false;
        displayNotice = null;
        displayCheckAt = Time.unscaledTime + 1f;
        PlayerPrefs.SetInt(DisplayModePref, (int)mode);
        PlayerPrefs.Save();
    }
    public void Complete()
    {
        if (Finished) return;
        Finished = true;
        player.InputEnabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Fail()
    {
        if (Finished || !Started) return;
        Failed = true;
        Finished = true;
        player.InputEnabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void InitStyles()
    {
        if (title != null) return;
        title = new GUIStyle(GUI.skin.label) { fontSize = 72, fontStyle = FontStyle.Bold };
        title.normal.textColor = new Color(.9f, .92f, .87f);
        subtitle = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        subtitle.normal.textColor = new Color(.57f, .77f, .7f);
        small = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        small.normal.textColor = new Color(.63f, .69f, .68f);
        body = new GUIStyle(GUI.skin.label) { fontSize = 19, wordWrap = true };
        body.normal.textColor = new Color(.86f, .89f, .86f);
        button = new GUIStyle(GUI.skin.button) { fontSize = 18, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(20, 12, 8, 8) };
        panel = Texture2D.whiteTexture;
    }

    void OnGUI()
    {
        InitStyles();
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));
        GUI.color = new Color(.018f, .028f, .034f, .82f);
        GUI.DrawTexture(new Rect(1132, 20, 125, 32), panel);
        GUI.color = Color.white;
        GUI.Label(new Rect(1142, 26, 105, 25), shownFps > 0 ? "FPS  " + shownFps : "FPS  —", subtitle);
        if (!Started || Paused || Finished)
        {
            GUI.color = new Color(.018f, .028f, .034f, .94f);
            GUI.DrawTexture(new Rect(0, 0, 650, 720), panel);
            GUI.color = Color.white;
            GUI.Label(new Rect(56, 60, 580, 30), "ВЫЖИВАНИЕ В МИРЭА   /   НОЧНОЙ КОРПУС", subtitle);
            if (settingsOpen)
            {
                GUI.Label(new Rect(50, 145, 590, 120), "НАСТРОЙКИ", title);
                GUI.Label(new Rect(57, 296, 475, 36), "РЕЖИМ ЭКРАНА", body);
                DisplayModeButton(FullScreenMode.Windowed, "Оконный режим", 348);
                DisplayModeButton(FullScreenMode.FullScreenWindow, "Полноэкранный без рамок", 406);
                DisplayModeButton(FullScreenMode.ExclusiveFullScreen, "Полноэкранный режим", 464);
                if (GUI.Button(new Rect(57, 552, 475, 50), "Назад  ←", button)) settingsOpen = false;
                if (!string.IsNullOrEmpty(displayNotice))
                    GUI.Label(new Rect(57, 615, 540, 28), displayNotice, small);
                GUI.Label(new Rect(57, 646, 540, 30), "ESC  назад", small);
                return;
            }
            GUI.Label(new Rect(50, 145, 590, 170), Failed ? "ВАС\nНАШЛИ" : Finished ? "ВЫХОД\nНАЙДЕН" : Paused ? "ПАУЗА" : "ВЫЖИВАНИЕ\nВ МИРЭА", title);
            GUI.Label(new Rect(57, 343, 510, 90), Failed ? "Аня услышала или заметила вас.\nПопробуйте идти тише и отвлечь её шумом." : Finished ? "Снаружи тихо. Слишком тихо.\nПервый маршрут пройден." : "23:47. Вы всё ещё в университете.\nНайдите ключ в аудитории 104 и откройте выход.", body);
            if (GUI.Button(new Rect(57, 463, 475, 54), Finished ? "Начать заново  →" : Paused ? "Продолжить  →" : "Войти в коридор  →", button))
            {
                if (Finished) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                else Begin();
            }
            if (GUI.Button(new Rect(57, 525, 475, 42), "Настройки  →", button)) settingsOpen = true;
            if (GUI.Button(new Rect(57, 579, 475, 42), "Выйти из игры", button)) Application.Quit();
            GUI.Label(new Rect(57, 646, 720, 30), "WASD  идти   SHIFT  бег   SPACE  прыжок   ESC  пауза", small);
            return;
        }
        GUI.Label(new Rect(35, 25, 600, 25), "ВЫЖИВАНИЕ В МИРЭА  /  ЭТАЖ 01", subtitle);
        GUI.Label(new Rect(35, 56, 650, 35), !HasKey ? "Найдите ключ · аудитория 104" :
            player.transform.position.z < -26 ? "Доберитесь до перехода" : "Откройте выход в восточном крыле", body);
        GUI.color = new Color(.92f, .95f, .86f, .85f);
        GUI.DrawTexture(new Rect(638, 358, 4, 4), panel);
        GUI.color = Color.white;
        if (player.Target != null)
        {
            GUI.color = new Color(.025f, .04f, .045f, .88f);
            GUI.DrawTexture(new Rect(365, 420, 550, 46), panel);
            GUI.color = Color.white;
            GUI.Label(new Rect(383, 429, 520, 34), "[ E ]   " + player.Target.Prompt, body);
        }
        if (Time.time < noticeUntil) GUI.Label(new Rect(250, 565, 800, 55), notice, body);
        GUI.Label(new Rect(35, 665, 1200, 28), "WASD  идти    SHIFT  бег    CTRL  красться    SPACE  прыжок    Q  отвлечь    E  действие    F  свет    ESC  пауза", small);
        GUI.Label(new Rect(1090, 665, 170, 28), HasKey ? "КЛЮЧ  /  ЕСТЬ" : "КЛЮЧ  /  —", subtitle);
        var distractions = player.GetComponent<CampusDistraction>();
        if (distractions != null)
            GUI.Label(new Rect(1000, 625, 270, 30), "ПРИМАНКИ  /  " + distractions.ThrowsLeft, subtitle);
    }

    void DisplayModeButton(FullScreenMode mode, string label, float y)
    {
        string marker = DisplayMode == mode ? "[X]  " : "[  ]  ";
        if (GUI.Button(new Rect(57, y, 475, 48), marker + label, button)) SetDisplayMode(mode);
    }
}
