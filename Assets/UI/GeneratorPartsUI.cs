
using TMPro;
using UnityEngine;

public class GeneratorPartsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text partsText;

    private void OnEnable()
    {
        GameProgress.OnPartsChanged += UpdateUI;
        UpdateUI(GameProgress.PartsCount);
    }

    private void OnDisable()
    {
        GameProgress.OnPartsChanged -= UpdateUI;
    }

    private void UpdateUI(int count)
    {
        if (partsText == null) return;

        partsText.text =
            $"Generator Parts: {count}/{GameProgress.RequiredParts}";
    }
}
