using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Sprite openSprite;
    private bool isOpen;

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;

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