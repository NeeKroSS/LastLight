using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BatteryUI : MonoBehaviour
{
    [SerializeField] private PlayerBattery playerBattery;
    [SerializeField] private Slider batterySlider;
    [SerializeField] private TMP_Text batteryText;
    [SerializeField] private Image batteryFill;

    private float shownPercent = -1f;
    private float targetPercent;

    private void Awake()
    {
        UiFactory.ApplyFont(batteryText);
    }

    private void OnEnable()
    {
        if (playerBattery == null)
            playerBattery = FindAnyObjectByType<PlayerBattery>();

        if (playerBattery == null) return;
        playerBattery.EnergyChanged += UpdateBatteryUI;
        UpdateBatteryUI(playerBattery.CurrentEnergy, playerBattery.MaxEnergy);
        shownPercent = targetPercent;
    }

    private void OnDisable()
    {
        if (playerBattery != null)
            playerBattery.EnergyChanged -= UpdateBatteryUI;
    }

    private void UpdateBatteryUI(float current, float max)
    {
        targetPercent = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (batteryText != null) batteryText.text = $"Battery: {Mathf.CeilToInt(targetPercent * 100f)}%";
    }

    private void Update()
    {
        // bar slides to the new value instead of jumping
        shownPercent = Mathf.MoveTowards(shownPercent, targetPercent, Time.unscaledDeltaTime * 0.8f);
        if (batterySlider != null) batterySlider.value = shownPercent;

        bool low = targetPercent <= 0.25f;
        float blink = low ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f) : 0f;

        if (batteryFill != null)
        {
            Color critical = new Color(1f, 0.16f, 0.2f, 1f);
            Color normal = Color.Lerp(critical, Color.white, Mathf.Clamp01(shownPercent / 0.35f));
            batteryFill.color = Color.Lerp(normal, critical, blink * 0.6f);
        }

        if (batteryText != null)
            batteryText.color = low ? Color.Lerp(UiFactory.TextMain, UiFactory.Warning, blink) : UiFactory.TextMain;
    }
}
