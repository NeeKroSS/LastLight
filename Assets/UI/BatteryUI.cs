
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BatteryUI : MonoBehaviour
{
    [SerializeField] private PlayerBattery playerBattery;
    [SerializeField] private Slider batterySlider;
    [SerializeField] private TMP_Text batteryText;

    private void OnEnable()
    {
        if (playerBattery == null) return;

        playerBattery.EnergyChanged += UpdateBatteryUI;

        UpdateBatteryUI(
            playerBattery.CurrentEnergy,
            playerBattery.MaxEnergy
        );
    }

    private void OnDisable()
    {
        if (playerBattery != null)
            playerBattery.EnergyChanged -= UpdateBatteryUI;
    }

    private void UpdateBatteryUI(float current, float max)
    {
        float percentage = current / max;

        if (batterySlider != null)
            batterySlider.value = percentage;

        if (batteryText != null)
            batteryText.text =
                $"{Mathf.CeilToInt(percentage * 100f)}%";
    }
}
