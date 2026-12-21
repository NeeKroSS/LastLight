using UnityEngine;

public class SequenceSwitch : Interactable
{
    [SerializeField] private SwitchSequencePuzzle puzzle;
    [SerializeField] private Sprite litSprite;
    [SerializeField] private string label = "A";

    private Sprite offSprite;
    private SpriteRenderer spriteRenderer;
    private bool lit;

    public override bool CanInteract =>
        base.CanInteract && !lit && puzzle != null && !puzzle.IsSolved && !puzzle.IsBusy;

    protected override string DefaultPrompt => $"Switch {label}";

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) offSprite = spriteRenderer.sprite;
    }

    public override void Interact()
    {
        if (puzzle != null) puzzle.Press(this);
    }

    public void SetLit(bool value)
    {
        lit = value;
        if (spriteRenderer != null && litSprite != null)
            spriteRenderer.sprite = value ? litSprite : offSprite;
    }

    public void SetError(bool value)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = value ? new Color(1f, 0.35f, 0.3f) : Color.white;
    }
}
