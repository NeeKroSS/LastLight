using UnityEngine;

public class LevelExit : Interactable
{
    [Header("Level Settings")]
    [SerializeField] private string nextSceneName;
    [SerializeField, Range(1, 3)] private int requiredPartId = 1;
    [SerializeField] private bool isFinalLevel;

    private bool isLoading;

    public override bool CanInteract => base.CanInteract && !isLoading;
    protected override string DefaultPrompt => isFinalLevel ? "Restore Power" : "Exit";

    public override void Interact()
    {
        if (isLoading) return;

        if (!GameProgress.HasPartsUpTo(requiredPartId))
        {
            Sfx.Play(Sfx.Id.Error);
            GameFlow.Toast($"Generator Part {requiredPartId} required");
            return;
        }

        isLoading = true;

        if (isFinalLevel)
        {
            GameFlow.ShowEnding();
            return;
        }

        GameFlow.CompleteLevel(nextSceneName, transform);
    }
}
