using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class UiFactory
{
    // Palette taken from the HUD frame: gunmetal frames, green energy accents.
    public static readonly Color Accent = new Color(0.26f, 0.9f, 0.54f);
    public static readonly Color Cyan = new Color(0.45f, 0.93f, 1f);
    public static readonly Color Warning = new Color(1f, 0.35f, 0.3f);
    public static readonly Color Gold = new Color(1f, 0.85f, 0.4f);
    public static readonly Color TextMain = new Color(0.92f, 0.95f, 0.97f);
    public static readonly Color TextDim = new Color(0.62f, 0.68f, 0.74f);
    public static readonly Color Dark = new Color(0.01f, 0.015f, 0.025f, 0.82f);

    // One sprite pixel = PixelScale canvas units (1920x1080 reference).
    public const float PixelScale = 3f;

    private static TMP_FontAsset font;
    private static Material outlineMaterial;

    public static TMP_FontAsset Font
    {
        get
        {
            if (font != null) return font;

            // Font asset made by the builder; the .ttf is only a fallback.
            font = UiSkin.Instance.fontAsset;
            Font source = UiSkin.Instance.pixelFont;
            if (font == null && source != null)
                font = TMP_FontAsset.CreateFontAsset(source, 48, 6, GlyphRenderMode.SDFAA, 1024, 1024);

            if (font != null)
            {
                // dark outline + drop shadow so text reads on any background
                outlineMaterial = new Material(font.material) { name = font.name + " Outline" };
                outlineMaterial.EnableKeyword(ShaderUtilities.Keyword_Outline);
                outlineMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.22f);
                outlineMaterial.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.02f, 0.03f, 0.04f, 1f));
                outlineMaterial.EnableKeyword(ShaderUtilities.Keyword_Underlay);
                outlineMaterial.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0f, 0f, 0f, 0.7f));
                outlineMaterial.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.6f);
                outlineMaterial.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.6f);
                if (outlineMaterial.HasProperty(ShaderUtilities.ID_Sharpness))
                    outlineMaterial.SetFloat(ShaderUtilities.ID_Sharpness, 0.6f);
            }

            if (font == null)
            {
                Debug.LogWarning("[Last Light] Pixel font missing - run Last Light > Build Game.");
                font = TMP_Settings.defaultFontAsset;
            }

            return font;
        }
    }

    public static void ApplyFont(TMP_Text label)
    {
        if (label == null || Font == null) return;
        label.font = Font;
        label.fontSharedMaterial = outlineMaterial != null ? outlineMaterial : Font.material;
    }

    public static Canvas CreateCanvas(string name, int sortingOrder, Transform parent = null)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        if (parent != null) go.transform.SetParent(parent, false);

        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    public static RectTransform SetRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax)
    {
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static RectTransform Group(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return SetRect(go, anchorMin, anchorMax);
    }

    public static Image MakePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        SetRect(go, anchorMin, anchorMax);
        var image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    // Pixel frame (9-slice) - used for windows, slots and bars.
    public static Image MakeFrame(Transform parent, string name, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax)
    {
        Image image = MakePanel(parent, name, Color.white, anchorMin, anchorMax);
        SetSliced(image, sprite);
        return image;
    }

    public static void SetSliced(Image image, Sprite sprite)
    {
        if (sprite == null)
        {
            image.color = Dark;
            return;
        }

        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1f / PixelScale;
    }

    // Window = dark full screen shade + framed box in the middle.
    public static RectTransform MakeWindow(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        out GameObject root, bool danger = false)
    {
        root = MakePanel(parent, name, Dark, Vector2.zero, Vector2.one).gameObject;
        UiSkin skin = UiSkin.Instance;
        Image frame = MakeFrame(root.transform, "Window", danger ? skin.panelDanger : skin.panel, anchorMin, anchorMax);
        return frame.rectTransform;
    }

    public static Image MakeDivider(Transform parent, string name, Color color, float y, float x0 = 0.12f, float x1 = 0.88f)
    {
        Image line = MakePanel(parent, name, color, new Vector2(x0, y), new Vector2(x1, y));
        line.rectTransform.sizeDelta = new Vector2(0f, PixelScale);
        line.raycastTarget = false;
        return line;
    }

    public static TextMeshProUGUI MakeText(Transform parent, string name, string text, float size,
        Color color, Vector2 anchorMin, Vector2 anchorMax,
        TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        SetRect(go, anchorMin, anchorMax);
        var label = go.GetComponent<TextMeshProUGUI>();
        ApplyFont(label);
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = align;
        label.raycastTarget = false;
        return label;
    }

    public static Button MakeButton(Transform parent, string name, string text,
        Vector2 anchorMin, Vector2 anchorMax, UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        SetRect(go, anchorMin, anchorMax);

        UiSkin skin = UiSkin.Instance;
        var image = go.GetComponent<Image>();
        var button = go.GetComponent<Button>();

        if (skin.button != null)
        {
            SetSliced(image, skin.button);
            button.transition = Selectable.Transition.SpriteSwap;
            SpriteState states = button.spriteState;
            states.highlightedSprite = skin.buttonSelected;
            states.selectedSprite = skin.buttonSelected;
            states.pressedSprite = skin.buttonPressed;
            button.spriteState = states;
        }
        else
        {
            image.color = new Color(0.08f, 0.2f, 0.16f, 1f);
        }

        button.onClick.AddListener(() => Sfx.Play(Sfx.Id.Click));
        button.onClick.AddListener(onClick);

        MakeText(go.transform, "Label", text, 44f, TextDim, Vector2.zero, Vector2.one);
        go.AddComponent<UiButtonFx>();
        return button;
    }

    // Small keyboard key, e.g. [E].
    public static RectTransform MakeKeycap(Transform parent, string name, string key, float height)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        float width = Mathf.Max(height * 0.95f, height * 0.45f * key.Length + height * 0.5f);
        rect.sizeDelta = new Vector2(width, height);

        var layout = go.GetComponent<LayoutElement>();
        layout.preferredWidth = width;
        layout.preferredHeight = height;

        Image image = go.GetComponent<Image>();
        if (UiSkin.Instance.keycap != null) SetSliced(image, UiSkin.Instance.keycap);
        else image.color = new Color(0.8f, 0.82f, 0.85f);

        TextMeshProUGUI label = MakeText(go.transform, "Key", key, height * 0.72f, new Color(0.08f, 0.1f, 0.12f),
            Vector2.zero, Vector2.one);
        if (Font != null) label.fontSharedMaterial = PlainMaterial();
        label.rectTransform.offsetMin = new Vector2(0f, height * 0.12f);
        return rect;
    }

    private static Material plainMaterial;

    // Same font without outline - dark text on light keys.
    private static Material PlainMaterial()
    {
        if (plainMaterial != null) return plainMaterial;
        plainMaterial = new Material(Font.material);
        plainMaterial.DisableKeyword(ShaderUtilities.Keyword_Outline);
        plainMaterial.DisableKeyword(ShaderUtilities.Keyword_Underlay);
        plainMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
        return plainMaterial;
    }

    // Horizontal row that sizes itself to its content (key + text).
    public static RectTransform MakeRow(Transform parent, string name, float spacing)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        go.transform.SetParent(parent, false);
        var layout = go.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = spacing;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        var fitter = go.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        return go.GetComponent<RectTransform>();
    }

    public static TextMeshProUGUI MakeRowText(Transform row, string name, string text, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(row, false);
        var label = go.GetComponent<TextMeshProUGUI>();
        ApplyFont(label);
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = TextAlignmentOptions.Left;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;

        var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        Object.DontDestroyOnLoad(go);
    }

    public static void Select(Selectable selectable)
    {
        if (selectable == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
