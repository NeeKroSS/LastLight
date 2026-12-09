using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelExit : Interactable
{
    [Header("Level Settings")]
    [SerializeField] private string nextSceneName;
    [SerializeField, Range(1, 3)] private int requiredPartId = 1;
    [SerializeField] private bool isFinalLevel;

    private bool isLoading;

    public override void Interact()
    {
        if (isLoading) return;

        for (int i = 1; i <= requiredPartId; i++)
        {
            if (!GameProgress.HasPart(i))
            {
                Debug.Log($"Missing generator part: {i}");
                return;
            }
        }

        if (isFinalLevel)
        {
            isLoading = true;
            ShowCompletionScreen();
            return;
        }

        if (string.IsNullOrWhiteSpace(nextSceneName) ||
            !Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError($"Scene not found: {nextSceneName}");
            return;
        }

        isLoading = true;
        SceneManager.LoadScene(nextSceneName);
    }

    private void ShowCompletionScreen()
    {
        Time.timeScale = 0f;

        var canvasObject = new GameObject("CompletionCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        var backdrop = new GameObject("Backdrop", typeof(RectTransform), typeof(Image));
        backdrop.transform.SetParent(canvasObject.transform, false);
        var backdropRect = backdrop.GetComponent<RectTransform>();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
        backdrop.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.07f, 0.94f);

        var titleObject = new GameObject("CompletionTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
        titleObject.transform.SetParent(backdrop.transform, false);
        var titleRect = titleObject.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.1f, 0.53f);
        titleRect.anchorMax = new Vector2(0.9f, 0.78f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;
        var title = titleObject.GetComponent<TextMeshProUGUI>();
        title.text = "GENERATOR RESTORED\nYOU MADE IT OUT";
        title.alignment = TextAlignmentOptions.Center;
        title.fontSize = 58f;
        title.color = new Color(0.72f, 0.94f, 1f);
        title.font = TMP_Settings.defaultFontAsset;

        var buttonObject = new GameObject("PlayAgainButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(backdrop.transform, false);
        var buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.35f, 0.3f);
        buttonRect.anchorMax = new Vector2(0.65f, 0.42f);
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;
        buttonObject.GetComponent<Image>().color = new Color(0.12f, 0.62f, 0.72f, 1f);
        buttonObject.GetComponent<Button>().onClick.AddListener(RestartGame);

        var buttonLabelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        buttonLabelObject.transform.SetParent(buttonObject.transform, false);
        var labelRect = buttonLabelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        var label = buttonLabelObject.GetComponent<TextMeshProUGUI>();
        label.text = "PLAY AGAIN";
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 30f;
        label.color = Color.white;
        label.font = TMP_Settings.defaultFontAsset;
    }

    private static void RestartGame()
    {
        Time.timeScale = 1f;
        GameProgress.ResetForNewGame();
        SceneManager.LoadScene(0);
    }
}
