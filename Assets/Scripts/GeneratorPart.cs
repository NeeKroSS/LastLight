
using UnityEngine;

public class GeneratorPart : Interactable
{
    [Header("Generator Part")]
    [SerializeField, Range(1, 3)]
    private int partId = 1;

    [Header("Optional Door")]
    [SerializeField] private DoorController exitDoor;

    private void Start()
    {
        if (GameProgress.HasPart(partId))
        {
            if (exitDoor != null)
                exitDoor.Open();

            gameObject.SetActive(false);
        }
    }

    public override void Interact()
    {
        bool collected = GameProgress.CollectPart(partId);

        if (!collected) return;

        if (exitDoor != null)
            exitDoor.Open();

        gameObject.SetActive(false);
    }
}
