using UnityEngine;
using UnityEngine.UI;

// Scales the HUD only by whole numbers (x1, x2, x3...) so the pixel art stays sharp.
[RequireComponent(typeof(CanvasScaler))]
public class PixelCanvasScaler : MonoBehaviour
{
    [Tooltip("Screen height needed for each extra step of scale.")]
    [SerializeField, Min(100f)] private float heightPerStep = 720f;

    private CanvasScaler scaler;
    private int lastHeight;

    private void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
    }

    private void Update()
    {
        if (Screen.height == lastHeight) return;
        lastHeight = Screen.height;
        scaler.scaleFactor = Mathf.Max(1, Mathf.FloorToInt(Screen.height / heightPerStep));
    }
}
