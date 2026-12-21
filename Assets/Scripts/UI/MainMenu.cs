using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private GameObject controlsPanel;
    private Button startButton;
    private TextMeshProUGUI title;
    private TextMeshProUGUI pressHint;
    private Image background;

    private void Start()
    {
        Time.timeScale = 1f;
        UiFactory.EnsureEventSystem();

        Canvas canvas = UiFactory.CreateCanvas("MainMenuCanvas", 10, transform);
        Transform root = canvas.transform;
        UiSkin skin = UiSkin.Instance;

        background = MakeBackground(root, skin.menuBackground);

        // darker strip on the left so the menu reads well over the art
        UiFactory.MakePanel(root, "Shade", new Color(0f, 0.01f, 0.02f, 0.45f), Vector2.zero, new Vector2(0.36f, 1f));

        title = UiFactory.MakeText(root, "Title", "LAST LIGHT", 190f, UiFactory.Accent,
            new Vector2(0.04f, 0.72f), new Vector2(0.7f, 0.94f), TextAlignmentOptions.Left);
        title.characterSpacing = 10f;

        UiFactory.MakeDivider(root, "Line", UiFactory.Accent, 0.715f, 0.045f, 0.36f);
        UiFactory.MakeText(root, "Subtitle", "Restore power before your battery runs out.",
            40f, UiFactory.TextDim, new Vector2(0.045f, 0.63f), new Vector2(0.7f, 0.7f), TextAlignmentOptions.Left);

        RectTransform menu = UiFactory.MakeFrame(root, "MenuWindow", skin.panel,
            new Vector2(0.045f, 0.14f), new Vector2(0.3f, 0.55f)).rectTransform;
        startButton = UiFactory.MakeButton(menu, "Start", "START",
            new Vector2(0.1f, 0.68f), new Vector2(0.9f, 0.9f), OnStart);
        UiFactory.MakeButton(menu, "Controls", "CONTROLS",
            new Vector2(0.1f, 0.39f), new Vector2(0.9f, 0.61f), ToggleControls);
        UiFactory.MakeButton(menu, "Quit", "QUIT",
            new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.32f), GameFlow.Quit);

        pressHint = UiFactory.MakeText(root, "Footer", "Arrows / Mouse - choose     Enter - confirm",
            30f, UiFactory.TextDim, new Vector2(0.045f, 0.03f), new Vector2(0.6f, 0.09f), TextAlignmentOptions.Left);

        BuildControls(root);
        UiFactory.Select(startButton);
    }

    private void BuildControls(Transform root)
    {
        RectTransform window = UiFactory.MakeWindow(root, "ControlsPanel",
            new Vector2(0.27f, 0.12f), new Vector2(0.73f, 0.88f), out controlsPanel);

        UiFactory.MakeText(window, "Title", "CONTROLS", 80f, UiFactory.Accent,
            new Vector2(0.05f, 0.84f), new Vector2(0.95f, 0.97f));
        UiFactory.MakeDivider(window, "Line", UiFactory.TextDim, 0.84f);

        (string[] keys, string action)[] rows =
        {
            (new[] { "A", "D" }, "move   (or arrows)"),
            (new[] { "SPACE" }, "jump"),
            (new[] { "E" }, "interact"),
            (new[] { "ESC" }, "pause"),
        };

        for (int i = 0; i < rows.Length; i++)
        {
            RectTransform row = UiFactory.MakeRow(window, $"Row{i}", 12f);
            row.anchorMin = row.anchorMax = new Vector2(0.5f, 0.76f - i * 0.085f);
            foreach (string key in rows[i].keys)
                UiFactory.MakeKeycap(row, key, key, 50f);
            UiFactory.MakeRowText(row, "Action", "  " + rows[i].action, 42f, UiFactory.TextMain);
        }

        UiFactory.MakeText(window, "Goal",
            "Your battery is your time <color=#42E58A>and</color> your health.\n" +
            "Collect energy cells, avoid hazards\nand find the 3 generator parts.",
            38f, UiFactory.TextDim, new Vector2(0.06f, 0.2f), new Vector2(0.94f, 0.42f));

        UiFactory.MakeButton(window, "Back", "BACK",
            new Vector2(0.3f, 0.05f), new Vector2(0.7f, 0.15f), ToggleControls);
        controlsPanel.SetActive(false);
    }

    // 640x360 pixel art, scaled to cover the whole screen without stretching.
    private static Image MakeBackground(Transform root, Sprite sprite)
    {
        Image image = UiFactory.MakePanel(root, "Background", Color.white, Vector2.zero, Vector2.one);
        image.raycastTarget = false;
        if (sprite == null)
        {
            image.color = new Color(0.01f, 0.02f, 0.03f, 0.6f);
            return image;
        }

        image.sprite = sprite;
        var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
        return image;
    }

    private void Update()
    {
        if (background != null)
        {
            // the lamp flickers now and then
            bool flicker = Mathf.PerlinNoise(Time.unscaledTime * 4f, 7.1f) > 0.78f;
            background.color = flicker ? new Color(0.8f, 0.85f, 0.85f) : Color.white;
        }

        if (title == null) return;
        float glow = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 1.6f);
        title.color = Color.Lerp(UiFactory.Accent, Color.white, glow * 0.35f);
        // rare flicker, like a failing light
        if (Mathf.PerlinNoise(Time.unscaledTime * 3f, 0.3f) > 0.82f) title.alpha = 0.55f;
        pressHint.alpha = 0.6f + 0.4f * glow;
    }

    private void OnStart()
    {
        if (GameFlow.Instance != null) GameFlow.Instance.NewGame();
    }

    private void ToggleControls()
    {
        controlsPanel.SetActive(!controlsPanel.activeSelf);
        if (!controlsPanel.activeSelf) UiFactory.Select(startButton);
        else UiFactory.Select(controlsPanel.GetComponentInChildren<Button>());
    }
}
