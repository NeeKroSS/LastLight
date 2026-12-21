using UnityEngine;

public class SwitchInteractable : Interactable
{
    [Header("Switch Settings")]
    [SerializeField] private DoorController targetDoor;
    [Tooltip("Optional: circuit that needs several switches.")]
    [SerializeField] private PowerCircuit circuit;
    [SerializeField] private Sprite activeSprite;

    private bool isActivated;

    public override bool CanInteract => base.CanInteract && !isActivated;
    protected override string DefaultPrompt => "Switch";

    public override void Interact()
    {
        if (isActivated) return;
        if (targetDoor == null && circuit == null)
        {
            Debug.LogWarning("Switch has no Target Door or Circuit!", this);
            return;
        }

        isActivated = true;
        Sfx.Play(Sfx.Id.Switch);

        if (targetDoor != null) targetDoor.Open();
        if (circuit != null) circuit.ReportPowered(this);

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            if (activeSprite != null) sprite.sprite = activeSprite;
            else sprite.color = new Color(0.55f, 1f, 0.72f, 1f);
        }
    }
}
