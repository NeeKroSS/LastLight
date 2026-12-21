using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactionRange = 1.5f;

    public static Interactable Focus { get; private set; }

    private PlayerMovement movement;
    private float nextScanTime;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void OnDisable()
    {
        Focus = null;
    }

    private void Update()
    {
        bool canAct = movement == null || movement.ControlEnabled;
        if (!canAct) { Focus = null; return; }
        if (Time.unscaledTime < nextScanTime) return;
        nextScanTime = Time.unscaledTime + 0.1f;
        Focus = FindClosest();
    }

    public void OnInteract(InputValue value)
    {
        if (!value.isPressed) return;
        if (movement != null && !movement.ControlEnabled) return;
        if (Time.timeScale <= 0f) return;

        Interactable closest = FindClosest();
        if (closest != null)
            closest.Interact();
    }

    private Interactable FindClosest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange);

        Interactable closest = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Interactable interactable = hits[i].GetComponentInParent<Interactable>();
            if (interactable == null || !interactable.CanInteract) continue;

            float distance = Vector2.Distance(transform.position, interactable.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = interactable;
            }
        }

        return closest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
