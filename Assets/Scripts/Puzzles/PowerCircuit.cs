using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerCircuit : MonoBehaviour
{
    [SerializeField, Min(1)] private int requiredSources = 2;
    [SerializeField] private DoorController[] doors;
    [SerializeField] private string circuitName = "Power";

    public int Powered => powered.Count;
    public int Required => requiredSources;
    public bool IsComplete => powered.Count >= requiredSources;

    public event Action<int, int> Changed;

    private readonly HashSet<UnityEngine.Object> powered = new();

    public void ReportPowered(UnityEngine.Object source, bool silent = false)
    {
        if (IsComplete || !powered.Add(source)) return;

        Changed?.Invoke(powered.Count, requiredSources);

        if (!silent)
            GameFlow.Toast($"{circuitName}: {powered.Count}/{requiredSources}");

        if (!IsComplete) return;

        foreach (DoorController door in doors)
        {
            if (door != null) door.Open();
        }
    }
}
