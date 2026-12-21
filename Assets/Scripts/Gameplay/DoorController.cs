using System;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Sprite openSprite;
    [Tooltip("Name shown in messages, e.g. \"Storage\".")]
    [SerializeField] private string doorName = "Door";

    public bool IsOpen => isOpen;
    public string DoorName => doorName;
    public event Action Opened;

    private bool isOpen;

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;

        Sfx.Play(Sfx.Id.Door);
        Opened?.Invoke();

        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (openSprite != null && renderer != null)
        {
            renderer.sprite = openSprite;
            Collider2D doorCollider = GetComponent<Collider2D>();
            if (doorCollider != null) doorCollider.enabled = false;
            return;
        }

        gameObject.SetActive(false);
    }
}
