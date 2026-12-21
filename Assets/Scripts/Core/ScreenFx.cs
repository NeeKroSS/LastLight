using UnityEngine;

public static class ScreenFx
{
    private static float shakeAmount;
    private static float shakeUntil;
    private static float shakeDuration;

    public static float Zoom { get; set; } = 1f;

    public static Vector3 ShakeOffset
    {
        get
        {
            float left = shakeUntil - Time.unscaledTime;
            if (left <= 0f) return Vector3.zero;

            float strength = shakeAmount * (left / shakeDuration);
            return new Vector3(
                (Mathf.PerlinNoise(Time.unscaledTime * 30f, 0f) - 0.5f) * 2f * strength,
                (Mathf.PerlinNoise(0f, Time.unscaledTime * 30f) - 0.5f) * 2f * strength,
                0f);
        }
    }

    public static void Shake(float amount, float duration)
    {
        shakeAmount = Mathf.Max(amount, ShakeOffset.magnitude);
        shakeDuration = Mathf.Max(0.01f, duration);
        shakeUntil = Time.unscaledTime + duration;
    }

    public static void Reset()
    {
        shakeUntil = 0f;
        Zoom = 1f;
    }
}
