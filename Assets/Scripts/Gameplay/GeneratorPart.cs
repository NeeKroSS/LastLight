using UnityEngine;

public class GeneratorPart : Interactable
{
    [Header("Generator Part")]
    [SerializeField, Range(1, 3)]
    private int partId = 1;

    [Header("Optional Door")]
    [Tooltip("Opens when all 3 parts are collected.")]
    [SerializeField] private DoorController exitDoor;

    [Tooltip("Optional: also counts as a power source for a circuit.")]
    [SerializeField] private PowerCircuit circuit;

    public int PartId => partId;
    protected override string DefaultPrompt => $"Generator Part {partId}";

    private void Start()
    {
        if (!GameProgress.HasPart(partId)) return;

        if (GameProgress.PartsCount >= GameProgress.RequiredParts && exitDoor != null)
            exitDoor.Open();

        if (circuit != null)
            circuit.ReportPowered(this, silent: true);

        gameObject.SetActive(false);
    }

    public override void Interact()
    {
        bool collected = GameProgress.CollectPart(partId);
        if (!collected) return;

        Sfx.Play(Sfx.Id.Part);
        GameFlow.Toast($"Generator Part {partId} acquired  ({GameProgress.PartsCount}/{GameProgress.RequiredParts})");

        if (GameProgress.PartsCount >= GameProgress.RequiredParts && exitDoor != null)
            exitDoor.Open();

        if (circuit != null)
            circuit.ReportPowered(this);

        gameObject.SetActive(false);
    }
}
