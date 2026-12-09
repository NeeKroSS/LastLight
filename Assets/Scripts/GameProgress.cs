
using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameProgress
{
    public const int RequiredParts = 3;

    private static readonly HashSet<int> collectedParts = new();

    public static int PartsCount => collectedParts.Count;

    public static event Action<int> OnPartsChanged;

    public static bool HasPart(int partId)
    {
        return collectedParts.Contains(partId);
    }

    public static bool CollectPart(int partId)
    {
        if (partId < 1 || partId > RequiredParts)
            return false;

        if (!collectedParts.Add(partId))
            return false;

        OnPartsChanged?.Invoke(PartsCount);

        Debug.Log($"Generator Parts: {PartsCount}/{RequiredParts}");

        return true;
    }

    public static void ResetForNewGame()
    {
        collectedParts.Clear();
        OnPartsChanged?.Invoke(0);
    }
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetProgress()
    {
        collectedParts.Clear();
        OnPartsChanged = null;
    }
}

