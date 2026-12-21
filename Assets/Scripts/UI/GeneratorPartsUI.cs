using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GeneratorPartsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text partsText;
    [SerializeField] private Image[] partIcons;

    private static readonly Color MissingColor = new Color(0f, 0f, 0f, 0.6f);
    private int shownCount = -1;

    private void Awake()
    {
        UiFactory.ApplyFont(partsText);
        foreach (TMP_Text label in GetComponentsInChildren<TMP_Text>(true))
            UiFactory.ApplyFont(label);
    }

    private void OnEnable()
    {
        GameProgress.OnPartsChanged += UpdateUI;
        shownCount = -1;
        UpdateUI(GameProgress.PartsCount);
    }

    private void OnDisable()
    {
        GameProgress.OnPartsChanged -= UpdateUI;
    }

    private void UpdateUI(int count)
    {
        if (partsText != null)
            partsText.text = $"Generator Parts: {count}/{GameProgress.RequiredParts}";

        if (partIcons != null)
        {
            for (int i = 0; i < partIcons.Length; i++)
            {
                if (partIcons[i] == null) continue;
                bool has = GameProgress.HasPart(i + 1);
                partIcons[i].color = has ? Color.white : MissingColor;
                if (has && shownCount >= 0 && i >= shownCount && isActiveAndEnabled)
                    StartCoroutine(Pop(partIcons[i].rectTransform));
            }
        }

        shownCount = count;
    }

    private static IEnumerator Pop(RectTransform icon)
    {
        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.unscaledDeltaTime;
            icon.localScale = Vector3.one * (1f + 0.6f * Mathf.Sin(Mathf.Clamp01(t / 0.35f) * Mathf.PI));
            yield return null;
        }

        icon.localScale = Vector3.one;
    }
}
