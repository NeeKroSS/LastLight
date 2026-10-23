
using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float rechargeAmount = 25f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerBattery battery))
        {
            if (battery.Recharge(rechargeAmount))
            {
                Destroy(gameObject);
            }
        }
    }
}
