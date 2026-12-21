using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GeneratorRepair : Interactable
{
    [SerializeField] private Sprite repairedSprite;
    [SerializeField, Min(0.5f)] private float chargeTime = 2.4f;
    [SerializeField, Min(0f)] private float lightBoost = 1.6f;

    private bool repaired;

    public override bool CanInteract => base.CanInteract && !repaired;
    protected override string DefaultPrompt => "Repair Generator";

    public override void Interact()
    {
        if (repaired) return;

        if (!GameProgress.HasAllParts)
        {
            Sfx.Play(Sfx.Id.Error);
            GameFlow.Toast($"Generator Parts: {GameProgress.PartsCount}/{GameProgress.RequiredParts} - missing parts");
            return;
        }

        repaired = true;
        StartCoroutine(RepairRoutine());
    }

    private IEnumerator RepairRoutine()
    {
        GameFlow.BeginFinale();

        PlayerBattery battery = FindAnyObjectByType<PlayerBattery>();
        if (battery != null)
        {
            battery.DrainPaused = true;
            battery.Recharge(battery.MaxEnergy);
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Sprite offSprite = sr != null ? sr.sprite : null;
        Light2D[] lights = FindObjectsByType<Light2D>(FindObjectsSortMode.None);
        float[] baseIntensity = new float[lights.Length];
        for (int i = 0; i < lights.Length; i++) baseIntensity[i] = lights[i].intensity;

        Sfx.Play(Sfx.Id.PowerUp);
        GameFlow.Toast("Installing generator parts...", chargeTime);

        float t = 0f;
        float nextSpark = 0f;
        while (t < chargeTime)
        {
            t += Time.deltaTime;
            float k = t / chargeTime;
            ScreenFx.Shake(0.04f + 0.18f * k, 0.15f);
            ScreenFx.Zoom = Mathf.Lerp(1f, 0.82f, Mathf.SmoothStep(0f, 1f, k));

            if (sr != null && repairedSprite != null)
                sr.sprite = Random.value < k * k ? repairedSprite : offSprite;

            if (t >= nextSpark)
            {
                nextSpark = t + Mathf.Lerp(0.25f, 0.04f, k);
                Spark.Burst(transform.position + (Vector3)Random.insideUnitCircle * 1.6f, 4);
            }

            yield return null;
        }

        if (sr != null && repairedSprite != null) sr.sprite = repairedSprite;
        Sfx.Play(Sfx.Id.Generator);
        ScreenFx.Shake(0.45f, 0.8f);
        Spark.Burst(transform.position, 40);
        GameFlow.Flash(Color.white, 0.6f);

        float lt = 0f;
        while (lt < 1.2f)
        {
            lt += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, lt / 1.2f);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null)
                    lights[i].intensity = baseIntensity[i] * Mathf.Lerp(1f, lightBoost, k);
            }

            yield return null;
        }

        GameFlow.Toast("POWER RESTORED", 2f);
        yield return new WaitForSeconds(1.4f);
        GameFlow.ShowEnding();
    }
}
