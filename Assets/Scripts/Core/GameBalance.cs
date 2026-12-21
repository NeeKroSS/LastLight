using UnityEngine;

[CreateAssetMenu(fileName = "GameBalance", menuName = "Last Light/Game Balance")]
public class GameBalance : ScriptableObject
{
    [Header("Battery")]
    [Min(1f)] public float maxEnergy = 100f;
    [Tooltip("Battery percent lost per second.")]
    [Min(0f)] public float drainPerSecond = 1.5f;
    [Range(0f, 1f)] public float lowBatteryThreshold = 0.25f;

    [Header("Energy Cells")]
    [Min(0f)] public float energyCellAmount = 25f;

    [Header("Damage")]
    [Min(0f)] public float spikeDamage = 15f;
    [Min(0f)] public float enemyDamage = 20f;
    [Min(0f)] public float machineDamage = 25f;
    [Tooltip("Invulnerability after a hit (seconds).")]
    [Min(0f)] public float invulnerabilityTime = 1f;
    public Vector2 knockback = new Vector2(6f, 7f);
    [Min(0f)] public float knockbackControlLock = 0.25f;

    [Header("Enemies")]
    [Min(0f)] public float enemyPatrolSpeed = 2f;

    [Header("Game Over")]
    [Tooltip("Delay before the game over screen.")]
    [Min(0f)] public float gameOverDelay = 0.8f;

    private static GameBalance instance;

    public static GameBalance Instance
    {
        get
        {
            if (instance != null) return instance;

            instance = Resources.Load<GameBalance>("GameBalance");
            if (instance == null)
            {
                instance = CreateInstance<GameBalance>();
                instance.hideFlags = HideFlags.DontSave;
            }

            return instance;
        }
    }
}
