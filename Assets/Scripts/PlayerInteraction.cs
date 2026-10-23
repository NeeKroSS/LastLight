
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactionRange = 1.5f;

    public void OnInteract(InputValue value)
    {
        if (!value.isPressed) return;

        InteractWithClosest();
    }

    private void InteractWithClosest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            interactionRange
        );

        Interactable closest = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            Interactable interactable =
                hit.GetComponentInParent<Interactable>();

            if (interactable == null) continue;

            float distance = Vector2.Distance(
                transform.position,
                interactable.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = interactable;
            }
        }

        if (closest != null)
        {
            closest.Interact();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}
