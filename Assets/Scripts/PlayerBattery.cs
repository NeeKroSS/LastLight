
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBattery : MonoBehaviour
{
    [Header("Battery Settings")]
    [SerializeField, Min(1f)]
    private float maxEnergy = 100f;

    [SerializeField, Min(0f)]
    private float drainPerSecond = 2f;

    public float CurrentEnergy { get; private set; }
    public float MaxEnergy => maxEnergy;

    public event Action<float, float> EnergyChanged;

    private bool isDead;

    private void Awake()
    {
        CurrentEnergy = maxEnergy;
    }

    private void Start()
    {
        EnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);
    }

    private void Update()
    {
        if (isDead) return;

        SetEnergy(CurrentEnergy - drainPerSecond * Time.deltaTime);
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

    private void SetEnergy(float value)
    {
        float newEnergy = Mathf.Clamp(value, 0f, maxEnergy);

        if (newEnergy == CurrentEnergy) return;

        CurrentEnergy = newEnergy;
        EnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);

        if (CurrentEnergy <= 0f)
        {
            isDead = true;
            RestartLevel();
        }
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
