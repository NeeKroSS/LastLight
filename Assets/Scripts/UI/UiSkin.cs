using TMPro;
using UnityEngine;

// Sprites and font used by every menu and screen. Filled in by Last Light > Build Game.
[CreateAssetMenu(menuName = "Last Light/UI Skin", fileName = "UiSkin")]
public class UiSkin : ScriptableObject
{
    [Header("Font")]
    public TMP_FontAsset fontAsset;
    public Font pixelFont;

    [Header("Frames (9-slice)")]
    public Sprite panel;
    public Sprite panelDanger;
    public Sprite button;
    public Sprite buttonSelected;
    public Sprite buttonPressed;
    public Sprite slot;
    public Sprite keycap;
    public Sprite barFill;

    [Header("Main menu")]
    public Sprite menuBackground;

    [Header("Icons")]
    public Sprite[] partIcons = new Sprite[3];

    private static UiSkin instance;

    public static UiSkin Instance
    {
        get
        {
            if (instance == null)
                instance = Resources.Load<UiSkin>("UiSkin");
            if (instance == null)
                instance = CreateInstance<UiSkin>();
            return instance;
        }
    }
}
