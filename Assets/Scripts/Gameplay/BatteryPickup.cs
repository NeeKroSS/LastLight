using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [Tooltip("Use energyCellAmount from GameBalance.")]
    [SerializeField] private bool useGameBalance = true;

    [SerializeField, Min(0f)]
    private float rechargeAmount = 25f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerBattery battery = other.GetComponentInParent<PlayerBattery>();
        if (battery == null) return;

        float amount = useGameBalance ? GameBalance.Instance.energyCellAmount : rechargeAmount;
        if (battery.Recharge(amount))
        {
            Sfx.Play(Sfx.Id.Pickup);
            GameProgress.CellsCollected++;
            Destroy(gameObject);
        }
    }
}
