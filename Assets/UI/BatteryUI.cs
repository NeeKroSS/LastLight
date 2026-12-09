using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BatteryUI : MonoBehaviour
{
    [SerializeField] private PlayerBattery playerBattery;
    [SerializeField] private Slider batterySlider;
    [SerializeField] private TMP_Text batteryText;
    [SerializeField] private Image batteryFill;

    private void OnEnable()
    {
        if (playerBattery == null) return;
        playerBattery.EnergyChanged += UpdateBatteryUI;
        UpdateBatteryUI(playerBattery.CurrentEnergy, playerBattery.MaxEnergy);
    }

    private void OnDisable()
    {
        if (playerBattery != null)
            playerBattery.EnergyChanged -= UpdateBatteryUI;
    }

    private void UpdateBatteryUI(float current, float max)
    {
        float percentage = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (batterySlider != null) batterySlider.value = percentage;
        if (batteryText != null) batteryText.text = $"{Mathf.CeilToInt(percentage * 100f)}%";
        if (batteryFill != null)
        {
            Color critical = new Color(1f, 0.16f, 0.2f, 1f);
            batteryFill.color = Color.Lerp(critical, Color.white, Mathf.Clamp01(percentage / 0.35f));
        }
    }
}