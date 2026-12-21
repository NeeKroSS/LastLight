using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Tooltip("Text after \"Press E\". Empty = default.")]
    [SerializeField] private string promptLabel = "";

    public virtual bool CanInteract => isActiveAndEnabled;

    public string Prompt => string.IsNullOrEmpty(promptLabel) ? DefaultPrompt : promptLabel;

    protected virtual string DefaultPrompt => "Interact";

    public abstract void Interact();
}
