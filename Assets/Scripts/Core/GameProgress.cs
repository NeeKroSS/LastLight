using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameProgress
{
    public const int RequiredParts = 3;

    private static readonly HashSet<int> collectedParts = new();
    private static readonly HashSet<int> partsAtLevelStart = new();

    public static int PartsCount => collectedParts.Count;
    public static int Deaths { get; set; }
    public static int CellsCollected { get; set; }
    public static float PlayTime { get; set; }
    public static bool HasAllParts => PartsCount >= RequiredParts;

    public static event Action<int> OnPartsChanged;

    public static bool HasPart(int partId)
    {
        return collectedParts.Contains(partId);
    }

    public static bool HasPartsUpTo(int partId)
    {
        for (int i = 1; i <= partId; i++)
        {
            if (!collectedParts.Contains(i))
                return false;
        }

        return true;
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

    public static void MarkLevelStart()
    {
        partsAtLevelStart.Clear();
        partsAtLevelStart.UnionWith(collectedParts);
    }

    public static void RevertToLevelStart()
    {
        collectedParts.Clear();
        collectedParts.UnionWith(partsAtLevelStart);
        OnPartsChanged?.Invoke(PartsCount);
    }

    public static void ResetForNewGame()
    {
        Deaths = 0;
        CellsCollected = 0;
        PlayTime = 0f;
        collectedParts.Clear();
        partsAtLevelStart.Clear();
        OnPartsChanged?.Invoke(0);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetProgress()
    {
        Deaths = 0;
        CellsCollected = 0;
        PlayTime = 0f;
        collectedParts.Clear();
        partsAtLevelStart.Clear();
        OnPartsChanged = null;
    }
}
