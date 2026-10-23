
using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerBattery battery))
        {
            battery.TakeEnergyDamage(battery.MaxEnergy);
        }
    }
}
