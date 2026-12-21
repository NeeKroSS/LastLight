using UnityEngine;

public class Hazard : MonoBehaviour
{
    public enum Kind { Spikes, Enemy, Machine }

    [SerializeField] private Kind kind = Kind.Spikes;
    [Tooltip("Use custom damage instead of GameBalance.")]
    [SerializeField] private bool overrideDamage;
    [SerializeField, Min(0f)] private float damage = 15f;

    public bool Active { get; set; } = true;

    private float Damage
    {
        get
        {
            if (overrideDamage) return damage;
            GameBalance b = GameBalance.Instance;
            return kind switch
            {
                Kind.Enemy => b.enemyDamage,
                Kind.Machine => b.machineDamage,
                _ => b.spikeDamage,
            };
        }
    }

    private void OnTriggerEnter2D(Collider2D other) => TryHit(other);
    private void OnTriggerStay2D(Collider2D other) => TryHit(other);
    private void OnCollisionEnter2D(Collision2D collision) => TryHit(collision.collider);
    private void OnCollisionStay2D(Collision2D collision) => TryHit(collision.collider);

    private void TryHit(Collider2D other)
    {
        if (!Active || !isActiveAndEnabled) return;

        PlayerBattery battery = other.GetComponentInParent<PlayerBattery>();
        if (battery != null)
            battery.TakeHit(Damage, transform.position);
    }
}
