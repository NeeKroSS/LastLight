using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBattery : MonoBehaviour
{
    [Header("Battery Settings")]
    [Tooltip("Use maxEnergy and drainPerSecond from GameBalance.")]
    [SerializeField] private bool useGameBalance = true;

    [SerializeField, Min(1f)]
    private float maxEnergy = 100f;

    [SerializeField, Min(0f)]
    private float drainPerSecond = 2f;

    public float CurrentEnergy { get; private set; }
    public float MaxEnergy => maxEnergy;
    public float Percent => maxEnergy > 0f ? CurrentEnergy / maxEnergy : 0f;
    public bool IsDead => isDead;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    public bool DrainPaused { get; set; }

    public event Action<float, float> EnergyChanged;
    public event Action<float> Damaged;
    public event Action Died;

    public static event Action<PlayerBattery> AnyPlayerDied;

    private bool isDead;
    private bool wasBlinking;
    private float invulnerableUntil;
    private SpriteRenderer spriteRenderer;
    private PlayerMovement movement;

    private void Awake()
    {
        if (useGameBalance)
        {
            GameBalance balance = GameBalance.Instance;
            maxEnergy = balance.maxEnergy;
            drainPerSecond = balance.drainPerSecond;
        }

        CurrentEnergy = maxEnergy;
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        EnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);
    }

    private void Update()
    {
        if (isDead) return;

        if (!DrainPaused)
            SetEnergy(CurrentEnergy - drainPerSecond * Time.deltaTime);

        if (spriteRenderer != null && (IsInvulnerable || wasBlinking))
        {
            wasBlinking = IsInvulnerable;
            Color c = spriteRenderer.color;
            c.a = IsInvulnerable && Mathf.Repeat(Time.time * 12f, 1f) < 0.5f ? 0.35f : 1f;
            spriteRenderer.color = c;
        }
    }

    public bool Recharge(float amount)
    {
        if (isDead || amount <= 0f || CurrentEnergy >= maxEnergy)
            return false;

        SetEnergy(CurrentEnergy + amount);
        return true;
    }

    public void TakeEnergyDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        SetEnergy(CurrentEnergy - amount);
    }

    public bool TakeHit(float amount, Vector2 sourcePosition)
    {
        if (isDead || amount <= 0f || IsInvulnerable || DrainPaused)
            return false;

        GameBalance balance = GameBalance.Instance;
        invulnerableUntil = Time.time + balance.invulnerabilityTime;

        Sfx.Play(Sfx.Id.Hurt);
        Damaged?.Invoke(amount);
        SetEnergy(CurrentEnergy - amount);

        if (!isDead && movement != null)
        {
            float side = transform.position.x >= sourcePosition.x ? 1f : -1f;
            movement.ApplyKnockback(
                new Vector2(side * balance.knockback.x, balance.knockback.y),
                balance.knockbackControlLock
            );
        }

        return true;
    }

    private void SetEnergy(float value)
    {
        float newEnergy = Mathf.Clamp(value, 0f, maxEnergy);

        if (Mathf.Approximately(newEnergy, CurrentEnergy) && newEnergy > 0f) return;

        CurrentEnergy = newEnergy;
        EnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);

        if (CurrentEnergy <= 0f && !isDead)
            Die();
    }

    private void Die()
    {
        isDead = true;

        if (movement != null)
            movement.SetControlEnabled(false);

        if (TryGetComponent(out Rigidbody2D body))
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0.35f, 0.35f, 0.4f, 1f);

        Sfx.Play(Sfx.Id.Death);
        Died?.Invoke();
        AnyPlayerDied?.Invoke(this);

        if (GameFlow.Instance == null)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
