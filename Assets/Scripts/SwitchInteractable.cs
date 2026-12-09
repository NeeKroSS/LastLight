using UnityEngine;

public class SwitchInteractable : Interactable
{
    [Header("Switch Settings")]
    [SerializeField] private DoorController targetDoor;
    [SerializeField] private Sprite activeSprite;

    private bool isActivated;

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
        {
            if (activeSprite != null) sprite.sprite = activeSprite;
            else sprite.color = new Color(0.55f, 1f, 0.72f, 1f);
        }

        Debug.Log("Switch activated!");
    }
}