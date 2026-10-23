
using UnityEngine;

public class SwitchInteractable : Interactable
{
    [Header("Switch Settings")]
    [SerializeField] private DoorController targetDoor;

    private bool isActivated = false;

    public override void Interact()
    {
        if (isActivated) return;

        if (targetDoor == null)
        {
            Debug.LogWarning("Target Door is missing!");
            return;
        }

        isActivated = true;

        targetDoor.Open();

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.color = Color.green;

        Debug.Log("Switch activated!");
    }
}
