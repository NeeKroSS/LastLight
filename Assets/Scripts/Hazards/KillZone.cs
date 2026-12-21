using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerBattery battery = other.GetComponentInParent<PlayerBattery>();
        if (battery == null)
            battery = other.GetComponentInChildren<PlayerBattery>();

        if (battery != null)
            battery.TakeEnergyDamage(battery.MaxEnergy);
    }
}
