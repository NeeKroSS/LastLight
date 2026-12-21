using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameFlow : MonoBehaviour
{
    public const string MainMenuScene = "MainMenu";
    public static readonly string[] LevelScenes =
    {
        "Level1_Awakening",
        "Level2_TechnicalZone",
        "Level3_TheEngineRoom",
    };
    private static readonly string[] LevelTitles =
    {
        "LEVEL 1 - AWAKENING",
        "LEVEL 2 - TECHNICAL ZONE",
        "LEVEL 3 - THE ENGINE ROOM",
    };
    private static readonly string[] LevelIntros =
    {
        "Service unit online. The main generator is down.\nFind the 3 missing generator parts.",
        "Part 2 is locked in the storage room.\nTwo switches restore its power.",
        "The main generator is at the end of this hall.\nBring all 3 parts and restart it.",
    };
    private static readonly string[] LevelOutros =
    {
        "Generator Part 1 secured.\nThe lift goes down to the Technical Zone.",
        "Generator Part 2 secured.\nNext stop: The Engine Room.",
        "",
    };

    public enum State { Menu, Playing, Paused, GameOver, LevelComplete, Ending }

    public static GameFlow Instance { get; private set; }
    public State Current { get; private set; } = State.Menu;

    private GameObject promptRoot;
    private TextMeshProUGUI promptLabel;
    private CanvasGroup toastGroup;
    private TextMeshProUGUI toastText;
    private CanvasGroup lowBatteryGroup;
    private Image fade;
    private Image flash;
    private GameObject pausePanel;
    private GameObject gameOverPanel;
    private Button pauseFirst;
    private Button gameOverFirst;

    private GameObject titleCard;
    private TextMeshProUGUI titleCardTitle;
    private TextMeshProUGUI titleCardBody;
    private RectTransform titleCardLine;

    private GameObject levelCompletePanel;
    private TextMeshProUGUI levelCompleteTitle;
    private TextMeshProUGUI levelCompleteBody;
    private Image[] partSlots;
    private Image batteryBar;
    private TextMeshProUGUI batteryLabel;
    private Button levelCompleteFirst;

    private GameObject endingPanel;
    private TextMeshProUGUI[] endingLines;
    private TextMeshProUGUI endingStats;
    private TextMeshProUGUI endingThanks;
    private GameObject endingButtons;
    private Button endingFirst;

    private float toastUntil;
    private bool loading;
    private string pendingScene;
    private PlayerBattery player;

    private static readonly Color EmptySlotColor = new Color(0f, 0f, 0f, 0.55f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        new GameObject("GameFlow").AddComponent<GameFlow>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Steady frame pacing - without vsync the jump looked choppy / torn.
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;

        Sfx.Prewarm();
        BuildUi();

        SceneManager.sceneLoaded += OnSceneLoaded;
        PlayerBattery.AnyPlayerDied += OnPlayerDied;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        PlayerBattery.AnyPlayerDied -= OnPlayerDied;
        Instance = null;
    }

    public static void Toast(string message, float duration = 2.2f)
    {
        if (Instance == null) { Debug.Log(message); return; }
        Instance.toastText.text = message;
        Instance.toastGroup.gameObject.SetActive(true);
        Instance.toastUntil = Time.unscaledTime + duration;
    }

    public static void Flash(Color color, float duration)
    {
        if (Instance == null) return;
        Instance.StartCoroutine(Instance.FlashRoutine(color, duration));
    }

    public static void LoadScene(string sceneName)
    {
        if (Instance == null) { SceneManager.LoadScene(sceneName); return; }
        Instance.StartCoroutine(Instance.FadeAndLoad(sceneName));
    }

    public static void CompleteLevel(string nextScene, Transform exit = null)
    {
        if (Instance == null) { SceneManager.LoadScene(nextScene); return; }
        Instance.EnterLevelComplete(nextScene, exit);
    }

    public static void BeginFinale()
    {
        if (Instance == null || Instance.Current != State.Playing) return;
        Instance.Current = State.Ending;
        Instance.FreezePlayer();
    }

    public static void ShowEnding()
    {
        if (Instance == null) return;
        Instance.Current = State.Ending;
        Instance.FreezePlayer();
        Instance.StartCoroutine(Instance.EndingRoutine());
    }

    public void NewGame()
    {
        GameProgress.ResetForNewGame();
        LoadScene(LevelScenes[0]);
    }

    public void RestartLevel()
    {
        GameProgress.RevertToLevelStart();
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(MainMenuScene))
            LoadScene(MainMenuScene);
        else
            LoadScene(SceneManager.GetSceneByBuildIndex(0).name);
    }

    public void Resume()
    {
        if (Current != State.Paused) return;
        Current = State.Playing;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void Pause()
    {
        if (Current != State.Playing) return;
        Current = State.Paused;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        UiFactory.Select(pauseFirst);
    }

    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllCoroutines();
        Time.timeScale = 1f;
        loading = false;
        ScreenFx.Reset();
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        endingPanel.SetActive(false);
        levelCompletePanel.SetActive(false);
        titleCard.SetActive(false);
        promptRoot.SetActive(false);
        lowBatteryGroup.gameObject.SetActive(false);
        SetAlpha(flash, 0f);

        player = FindAnyObjectByType<PlayerBattery>();
        Current = player != null ? State.Playing : State.Menu;
        UiFactory.EnsureEventSystem();

        if (player != null)
        {
            GameProgress.MarkLevelStart();
            StartCoroutine(LevelIntroRoutine(System.Array.IndexOf(LevelScenes, scene.name)));
        }
        else
        {
            StartCoroutine(FadeTo(0f, 0.5f));
        }
    }

    private void Update()
    {
        if (Current == State.Playing)
            GameProgress.PlayTime += Time.deltaTime;

        Interactable focus = Current == State.Playing ? PlayerInteraction.Focus : null;
        if (promptRoot.activeSelf != (focus != null)) promptRoot.SetActive(focus != null);
        if (focus != null && promptLabel.text != focus.Prompt) promptLabel.text = focus.Prompt;

        float toastLeft = toastUntil - Time.unscaledTime;
        toastGroup.alpha = Mathf.Clamp01(toastLeft / 0.4f);
        if (toastGroup.gameObject.activeSelf != toastLeft > 0f) toastGroup.gameObject.SetActive(toastLeft > 0f);

        bool low = Current == State.Playing && player != null && !player.IsDead &&
                   player.Percent <= GameBalance.Instance.lowBatteryThreshold;
        if (lowBatteryGroup.gameObject.activeSelf != low) lowBatteryGroup.gameObject.SetActive(low);
        if (low) lowBatteryGroup.alpha = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 8f);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || loading) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (Current == State.Playing) Pause();
            else if (Current == State.Paused) Resume();
        }

        if (Current == State.GameOver && gameOverPanel.activeSelf && keyboard.rKey.wasPressedThisFrame)
            RestartLevel();
    }

    private void OnPlayerDied(PlayerBattery battery)
    {
        if (Current != State.Playing) return;
        GameProgress.Deaths++;
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        Current = State.GameOver;
        ScreenFx.Shake(0.3f, 0.5f);
        StartCoroutine(FlashRoutine(new Color(1f, 0.2f, 0.15f), 0.4f));
        yield return new WaitForSecondsRealtime(GameBalance.Instance.gameOverDelay);
        gameOverPanel.SetActive(true);
        UiFactory.Select(gameOverFirst);
    }

    private void FreezePlayer()
    {
        if (player == null) return;
        player.DrainPaused = true;
        if (player.TryGetComponent(out PlayerMovement movement))
            movement.SetControlEnabled(false);
    }

    // Level start: robot steps out of the lift, title card types in.
    private IEnumerator LevelIntroRoutine(int levelIndex)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();
        if (movement != null) movement.SetControlEnabled(false);
        player.DrainPaused = true;
        if (sprite != null) SetAlpha(sprite, 0f);

        ScreenFx.Zoom = 0.85f;
        yield return FadeTo(0f, 0.5f);

        Sfx.Play(Sfx.Id.Arrive);
        Spark.Burst(player.transform.position, 14, new Color(0.45f, 0.95f, 1f));
        ScreenFx.Shake(0.12f, 0.3f);

        float t = 0f;
        Vector3 baseScale = player.transform.localScale;
        while (t < 0.45f)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / 0.45f);
            if (sprite != null) SetAlpha(sprite, k);
            player.transform.localScale = new Vector3(baseScale.x, baseScale.y * Mathf.Lerp(0.2f, 1f, Back(k)), baseScale.z);
            ScreenFx.Zoom = Mathf.Lerp(0.85f, 1f, Mathf.SmoothStep(0f, 1f, k));
            yield return null;
        }

        player.transform.localScale = baseScale;
        ScreenFx.Zoom = 1f;
        if (movement != null) movement.SetControlEnabled(true);
        player.DrainPaused = false;

        if (levelIndex < 0) yield break;

        titleCard.SetActive(true);
        SetCardAlpha(1f);
        titleCardBody.text = LevelIntros[levelIndex];
        titleCardBody.maxVisibleCharacters = 0;
        titleCardLine.localScale = new Vector3(0f, 1f, 1f);
        yield return Typewriter(titleCardTitle, LevelTitles[levelIndex], 0.035f);
        yield return Stretch(titleCardLine, 0.3f);
        yield return Typewriter(titleCardBody, LevelIntros[levelIndex], 0.015f);
        yield return new WaitForSeconds(2.2f);

        float f = 0f;
        while (f < 0.6f)
        {
            f += Time.unscaledDeltaTime;
            SetCardAlpha(1f - f / 0.6f);
            yield return null;
        }

        titleCard.SetActive(false);
    }

    // Level end: robot walks into the lift, doors shut, summary screen.
    private void EnterLevelComplete(string nextScene, Transform exit)
    {
        if (Current != State.Playing) return;
        Current = State.LevelComplete;
        pendingScene = nextScene;
        FreezePlayer();
        StartCoroutine(LevelCompleteRoutine(exit));
    }

    private IEnumerator LevelCompleteRoutine(Transform exit)
    {
        int index = System.Array.IndexOf(LevelScenes, SceneManager.GetActiveScene().name);
        int battery = player != null ? Mathf.CeilToInt(player.Percent * 100f) : 0;

        if (player != null && exit != null)
        {
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.bodyType = RigidbodyType2D.Kinematic;
            }

            Vector3 start = player.transform.position;
            Vector3 target = new Vector3(exit.position.x, start.y, start.z);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                player.transform.position = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t / 0.5f));
                yield return null;
            }

            Sfx.Play(Sfx.Id.Lift);
            SpriteRenderer sprite = player.GetComponent<SpriteRenderer>();
            Vector3 baseScale = player.transform.localScale;
            t = 0f;
            while (t < 0.6f)
            {
                t += Time.deltaTime;
                float k = t / 0.6f;
                if (sprite != null) SetAlpha(sprite, 1f - k);
                player.transform.localScale = new Vector3(baseScale.x * (1f - 0.6f * k), baseScale.y, baseScale.z);
                ScreenFx.Zoom = Mathf.Lerp(1f, 0.8f, Mathf.SmoothStep(0f, 1f, k));
                ScreenFx.Shake(0.06f, 0.1f);
                yield return null;
            }
        }

        Spark.Burst(exit != null ? exit.position : Vector3.zero, 20, new Color(0.3f, 1f, 0.5f));
        Sfx.Play(Sfx.Id.LevelComplete);
        yield return FlashRoutine(Color.white, 0.35f);

        levelCompleteTitle.text = index >= 0 ? $"{LevelTitles[index]}\nCOMPLETE" : "SECTOR CLEAR";
        levelCompleteBody.text = index >= 0 ? LevelOutros[index] : "";
        levelCompleteBody.maxVisibleCharacters = 0;
        levelCompleteFirst.gameObject.SetActive(false);
        batteryBar.fillAmount = 0f;
        batteryLabel.text = "Battery: 0%";
        foreach (Image slot in partSlots)
        {
            slot.color = EmptySlotColor;
            slot.rectTransform.localScale = Vector3.one;
        }

        levelCompletePanel.SetActive(true);
        yield return Typewriter(levelCompleteTitle, levelCompleteTitle.text, 0.03f);

        for (int i = 0; i < partSlots.Length; i++)
        {
            if (!GameProgress.HasPart(i + 1)) continue;
            yield return Pop(partSlots[i], Color.white);
        }

        float b = 0f;
        while (b < 0.8f)
        {
            b += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0f, 1f, b / 0.8f) * battery / 100f;
            batteryBar.fillAmount = k;
            batteryLabel.text = $"Battery: {Mathf.RoundToInt(k * 100f)}%";
            yield return null;
        }

        yield return Typewriter(levelCompleteBody, levelCompleteBody.text, 0.02f);

        levelCompleteFirst.gameObject.SetActive(true);
        UiFactory.Select(levelCompleteFirst);
    }

    private void ContinueToNextLevel()
    {
        if (Current != State.LevelComplete || string.IsNullOrEmpty(pendingScene)) return;
        Sfx.Play(Sfx.Id.Lift);
        LoadScene(pendingScene);
    }

    private IEnumerator EndingRoutine()
    {
        yield return FadeTo(1f, 0.6f);

        foreach (TextMeshProUGUI line in endingLines) line.maxVisibleCharacters = 0;
        endingStats.alpha = 0f;
        endingThanks.alpha = 0f;
        endingButtons.SetActive(false);
        endingPanel.SetActive(true);

        yield return FadeTo(0f, 0.6f);

        foreach (TextMeshProUGUI line in endingLines)
        {
            Sfx.Play(Sfx.Id.Switch);
            yield return Typewriter(line, line.text, 0.04f);
            yield return Punch(line.rectTransform);
            yield return new WaitForSeconds(0.25f);
        }

        Sfx.Play(Sfx.Id.LevelComplete);
        int minutes = Mathf.FloorToInt(GameProgress.PlayTime / 60f);
        int seconds = Mathf.FloorToInt(GameProgress.PlayTime % 60f);
        endingStats.text =
            $"Time: {minutes:00}:{seconds:00}     Energy cells: {GameProgress.CellsCollected}     " +
            $"System failures: {GameProgress.Deaths}";
        yield return FadeText(endingStats, 0.8f);
        yield return FadeText(endingThanks, 0.8f);

        endingButtons.SetActive(true);
        UiFactory.Select(endingFirst);

        while (endingPanel.activeSelf)
        {
            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.unscaledTime * 2.5f);
            endingLines[0].color = Color.Lerp(Color.white, UiFactory.Accent, pulse);
            yield return null;
        }
    }

    // ---- helpers ----

    private IEnumerator Typewriter(TMP_Text label, string text, float perChar)
    {
        label.text = text;
        label.ForceMeshUpdate();
        int total = label.textInfo.characterCount;
        for (int i = 0; i <= total; i++)
        {
            label.maxVisibleCharacters = i;
            if (i % 3 == 0) Sfx.Play(Sfx.Id.Type, 0.5f);
            yield return new WaitForSecondsRealtime(perChar);
        }

        label.maxVisibleCharacters = 99999;
    }

    private static IEnumerator Pop(Image image, Color color)
    {
        Sfx.Play(Sfx.Id.Part, 0.7f);
        image.color = color;
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            float s = 1f + 0.5f * Mathf.Sin(Mathf.Clamp01(t / 0.3f) * Mathf.PI);
            image.rectTransform.localScale = Vector3.one * s;
            yield return null;
        }

        image.rectTransform.localScale = Vector3.one;
    }

    private static IEnumerator Stretch(RectTransform rect, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            rect.localScale = new Vector3(Mathf.SmoothStep(0f, 1f, t / duration), 1f, 1f);
            yield return null;
        }

        rect.localScale = Vector3.one;
    }

    private static IEnumerator Punch(RectTransform rect)
    {
        float t = 0f;
        while (t < 0.2f)
        {
            t += Time.unscaledDeltaTime;
            rect.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(Mathf.Clamp01(t / 0.2f) * Mathf.PI));
            yield return null;
        }

        rect.localScale = Vector3.one;
    }

    private static IEnumerator FadeText(TMP_Text label, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            label.alpha = t / duration;
            yield return null;
        }

        label.alpha = 1f;
    }

    private IEnumerator FlashRoutine(Color color, float duration)
    {
        color.a = 0.85f;
        flash.color = color;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(flash, 0.85f * (1f - t / duration));
            yield return null;
        }

        SetAlpha(flash, 0f);
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        if (loading) yield break;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene not in Build Settings: {sceneName}");
            yield break;
        }

        loading = true;
        Time.timeScale = 1f;
        yield return FadeTo(1f, 0.45f);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeTo(float target, float duration)
    {
        float start = fade.color.a;
        float t = 0f;
        fade.raycastTarget = target > 0.5f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(fade, Mathf.Lerp(start, target, t / duration));
            yield return null;
        }

        SetAlpha(fade, target);
    }

    private void SetCardAlpha(float alpha)
    {
        titleCardTitle.alpha = alpha;
        titleCardBody.alpha = alpha;
        SetAlpha(titleCardLine.GetComponent<Image>(), alpha);
    }

    private static void SetAlpha(Graphic graphic, float alpha)
    {
        Color c = graphic.color;
        c.a = alpha;
        graphic.color = c;
    }

    private static void SetAlpha(SpriteRenderer sprite, float alpha)
    {
        Color c = sprite.color;
        c.a = alpha;
        sprite.color = c;
    }

    private static float Back(float t)
    {
        const float s = 1.70158f;
        t -= 1f;
        return t * t * ((s + 1f) * t + s) + 1f;
    }

    // ---- UI ----

    private void BuildUi()
    {
        Canvas canvas = UiFactory.CreateCanvas("GameFlowCanvas", 500, transform);
        Transform root = canvas.transform;
        UiSkin skin = UiSkin.Instance;

        // "Press [E] Switch" - bottom centre
        RectTransform prompt = UiFactory.MakeRow(root, "InteractPrompt", 14f);
        prompt.anchorMin = prompt.anchorMax = new Vector2(0.5f, 0.12f);
        UiFactory.SetSliced(prompt.gameObject.AddComponent<Image>(), skin.panel);
        prompt.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(26, 30, 14, 14);
        UiFactory.MakeRowText(prompt, "Press", "Press", 40f, UiFactory.TextDim);
        UiFactory.MakeKeycap(prompt, "Key", "E", 46f);
        promptLabel = UiFactory.MakeRowText(prompt, "Action", "", 40f, UiFactory.TextMain);
        promptRoot = prompt.gameObject;
        promptRoot.SetActive(false);

        // Toast - small framed message under the top edge
        RectTransform toast = UiFactory.MakeRow(root, "Toast", 0f);
        toast.anchorMin = toast.anchorMax = new Vector2(0.5f, 0.8f);
        UiFactory.SetSliced(toast.gameObject.AddComponent<Image>(), skin.panel);
        toast.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(34, 34, 14, 14);
        toastText = UiFactory.MakeRowText(toast, "Text", "", 42f, UiFactory.Accent);
        toastGroup = toast.gameObject.AddComponent<CanvasGroup>();
        toastGroup.blocksRaycasts = false;
        toast.gameObject.SetActive(false);

        RectTransform low = UiFactory.MakeRow(root, "LowBattery", 0f);
        low.anchorMin = low.anchorMax = new Vector2(0.5f, 0.92f);
        UiFactory.SetSliced(low.gameObject.AddComponent<Image>(), skin.panelDanger);
        low.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(30, 30, 10, 10);
        UiFactory.MakeRowText(low, "Text", "! LOW BATTERY !", 40f, UiFactory.Warning);
        lowBatteryGroup = low.gameObject.AddComponent<CanvasGroup>();
        lowBatteryGroup.blocksRaycasts = false;
        low.gameObject.SetActive(false);

        // Level title card
        titleCard = UiFactory.Group(root, "TitleCard", new Vector2(0.1f, 0.55f), new Vector2(0.9f, 0.85f)).gameObject;
        titleCardTitle = UiFactory.MakeText(titleCard.transform, "Title", "", 96f, UiFactory.Accent,
            new Vector2(0f, 0.52f), new Vector2(1f, 1f));
        titleCardTitle.characterSpacing = 6f;
        titleCardLine = UiFactory.MakeDivider(titleCard.transform, "Line", UiFactory.Accent, 0.5f, 0.25f, 0.75f).rectTransform;
        titleCardBody = UiFactory.MakeText(titleCard.transform, "Body", "", 44f, UiFactory.TextMain,
            new Vector2(0f, 0f), new Vector2(1f, 0.46f));
        titleCard.SetActive(false);

        // Pause
        RectTransform pause = UiFactory.MakeWindow(root, "PausePanel",
            new Vector2(0.35f, 0.24f), new Vector2(0.65f, 0.78f), out pausePanel);
        UiFactory.MakeText(pause, "Title", "PAUSED", 96f, UiFactory.Accent,
            new Vector2(0.05f, 0.76f), new Vector2(0.95f, 0.95f));
        UiFactory.MakeDivider(pause, "Line", UiFactory.TextDim, 0.75f);
        pauseFirst = UiFactory.MakeButton(pause, "Resume", "RESUME",
            new Vector2(0.15f, 0.54f), new Vector2(0.85f, 0.68f), Resume);
        UiFactory.MakeButton(pause, "Restart", "RESTART LEVEL",
            new Vector2(0.15f, 0.37f), new Vector2(0.85f, 0.51f), RestartLevel);
        UiFactory.MakeButton(pause, "Menu", "MAIN MENU",
            new Vector2(0.15f, 0.2f), new Vector2(0.85f, 0.34f), GoToMenu);
        UiFactory.MakeText(pause, "Hint", "Esc - resume", 32f, UiFactory.TextDim,
            new Vector2(0.05f, 0.04f), new Vector2(0.95f, 0.14f));
        pausePanel.SetActive(false);

        // Game over
        RectTransform over = UiFactory.MakeWindow(root, "GameOverPanel",
            new Vector2(0.3f, 0.22f), new Vector2(0.7f, 0.8f), out gameOverPanel, true);
        UiFactory.MakeText(over, "Title", "SYSTEM FAILURE", 100f, UiFactory.Warning,
            new Vector2(0.04f, 0.74f), new Vector2(0.96f, 0.95f));
        UiFactory.MakeDivider(over, "Line", UiFactory.Warning, 0.72f);
        UiFactory.MakeText(over, "Subtitle", "Battery: 0%", 48f, UiFactory.TextMain,
            new Vector2(0.05f, 0.57f), new Vector2(0.95f, 0.7f));
        gameOverFirst = UiFactory.MakeButton(over, "Retry", "TRY AGAIN",
            new Vector2(0.2f, 0.38f), new Vector2(0.8f, 0.52f), RestartLevel);
        UiFactory.MakeButton(over, "Menu", "MAIN MENU",
            new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.34f), GoToMenu);
        RectTransform overHint = UiFactory.MakeRow(over, "Hint", 10f);
        overHint.anchorMin = overHint.anchorMax = new Vector2(0.5f, 0.09f);
        UiFactory.MakeKeycap(overHint, "Key", "R", 38f);
        UiFactory.MakeRowText(overHint, "Text", "try again", 32f, UiFactory.TextDim);
        gameOverPanel.SetActive(false);

        // Level complete summary
        RectTransform lc = UiFactory.MakeWindow(root, "LevelCompletePanel",
            new Vector2(0.24f, 0.07f), new Vector2(0.76f, 0.93f), out levelCompletePanel);
        levelCompleteTitle = UiFactory.MakeText(lc, "Title", "", 80f, UiFactory.Accent,
            new Vector2(0.04f, 0.76f), new Vector2(0.96f, 0.96f));
        UiFactory.MakeDivider(lc, "Line", UiFactory.TextDim, 0.75f);
        UiFactory.MakeText(lc, "PartsLabel", "GENERATOR PARTS", 38f, UiFactory.TextDim,
            new Vector2(0.1f, 0.67f), new Vector2(0.9f, 0.73f));
        partSlots = new Image[GameProgress.RequiredParts];
        for (int i = 0; i < partSlots.Length; i++)
        {
            float x = 0.5f + (i - 1) * 0.16f;
            Image slot = UiFactory.MakeFrame(lc, $"PartSlot{i + 1}", skin.slot,
                new Vector2(x - 0.065f, 0.5f), new Vector2(x + 0.065f, 0.66f));
            partSlots[i] = MakePartIcon(slot.transform, i);
        }

        UiFactory.MakeText(lc, "BatteryTitle", "BATTERY LEFT", 34f, UiFactory.TextDim,
            new Vector2(0.1f, 0.43f), new Vector2(0.9f, 0.48f));
        Image barBack = UiFactory.MakeFrame(lc, "BatteryBack", skin.slot,
            new Vector2(0.2f, 0.37f), new Vector2(0.8f, 0.43f));
        batteryBar = UiFactory.MakePanel(barBack.transform, "BatteryFill", UiFactory.Accent, Vector2.zero, Vector2.one);
        batteryBar.rectTransform.offsetMin = new Vector2(UiFactory.PixelScale * 3f, UiFactory.PixelScale * 3f);
        batteryBar.rectTransform.offsetMax = new Vector2(-UiFactory.PixelScale * 3f, -UiFactory.PixelScale * 3f);
        batteryBar.sprite = skin.barFill != null
            ? skin.barFill
            : Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
        batteryBar.type = Image.Type.Filled;
        batteryBar.fillMethod = Image.FillMethod.Horizontal;
        batteryLabel = UiFactory.MakeText(barBack.transform, "BatteryLabel", "", 34f, UiFactory.TextMain,
            Vector2.zero, Vector2.one);
        levelCompleteBody = UiFactory.MakeText(lc, "Body", "", 40f, UiFactory.TextMain,
            new Vector2(0.06f, 0.18f), new Vector2(0.94f, 0.34f));
        levelCompleteFirst = UiFactory.MakeButton(lc, "Continue", "CONTINUE",
            new Vector2(0.3f, 0.05f), new Vector2(0.7f, 0.15f), ContinueToNextLevel);
        levelCompletePanel.SetActive(false);

        // Ending
        endingPanel = UiFactory.MakePanel(root, "EndingPanel", new Color(0.01f, 0.02f, 0.03f, 0.97f),
            Vector2.zero, Vector2.one).gameObject;
        Transform ep = endingPanel.transform;
        endingLines = new[]
        {
            UiFactory.MakeText(ep, "Line1", "SYSTEM ONLINE", 140f, UiFactory.Accent,
                new Vector2(0.05f, 0.72f), new Vector2(0.95f, 0.88f)),
            UiFactory.MakeText(ep, "Line2", "MISSION COMPLETE", 80f, UiFactory.TextMain,
                new Vector2(0.05f, 0.62f), new Vector2(0.95f, 0.72f)),
            UiFactory.MakeText(ep, "Line3", "POWER RESTORED", 80f, UiFactory.Gold,
                new Vector2(0.05f, 0.53f), new Vector2(0.95f, 0.62f)),
        };
        Image statsFrame = UiFactory.MakeFrame(ep, "StatsFrame", skin.panel,
            new Vector2(0.2f, 0.41f), new Vector2(0.8f, 0.51f));
        endingStats = UiFactory.MakeText(statsFrame.transform, "Stats", "", 40f, UiFactory.TextMain,
            Vector2.zero, Vector2.one);
        endingThanks = UiFactory.MakeText(ep, "Thanks", "THANKS FOR PLAYING", 52f, UiFactory.Accent,
            new Vector2(0.05f, 0.32f), new Vector2(0.95f, 0.39f));

        endingButtons = UiFactory.Group(ep, "Buttons", Vector2.zero, Vector2.one).gameObject;
        endingFirst = UiFactory.MakeButton(endingButtons.transform, "PlayAgain", "PLAY AGAIN",
            new Vector2(0.39f, 0.18f), new Vector2(0.61f, 0.27f), NewGame);
        UiFactory.MakeButton(endingButtons.transform, "Menu", "MAIN MENU",
            new Vector2(0.39f, 0.07f), new Vector2(0.61f, 0.16f), GoToMenu);
        endingPanel.SetActive(false);

        flash = UiFactory.MakePanel(root, "Flash", new Color(1f, 1f, 1f, 0f), Vector2.zero, Vector2.one);
        flash.raycastTarget = false;

        fade = UiFactory.MakePanel(root, "Fade", new Color(0f, 0f, 0f, 1f), Vector2.zero, Vector2.one);
        fade.raycastTarget = false;
    }

    private static Image MakePartIcon(Transform slot, int index)
    {
        Sprite[] icons = UiSkin.Instance.partIcons;
        Sprite icon = icons != null && index < icons.Length ? icons[index] : null;
        Image image = UiFactory.MakePanel(slot, "Icon", EmptySlotColor, Vector2.zero, Vector2.one);
        image.rectTransform.offsetMin = Vector2.one * 14f;
        image.rectTransform.offsetMax = Vector2.one * -14f;
        if (icon != null)
        {
            image.sprite = icon;
            image.preserveAspect = true;
        }

        return image;
    }
}
