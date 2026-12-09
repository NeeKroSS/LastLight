using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private bool followVerticalMovement;
    [SerializeField] private float fixedCameraY = 1.6f;

    [Header("Interior Background Bounds")]
    [SerializeField] private Vector2 backgroundMin = new Vector2(-7.5f, -6.4f);
    [SerializeField] private Vector2 backgroundMax = new Vector2(120.5f, 9.6f);

    private Vector3 velocity = Vector3.zero;
    private Camera attachedCamera;

    private void Awake()
    {
        attachedCamera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(
            target.position.x + offset.x,
            followVerticalMovement ? target.position.y + offset.y : fixedCameraY,
            transform.position.z
        );

        if (attachedCamera != null && attachedCamera.orthographic)
        {
            float halfHeight = attachedCamera.orthographicSize;
            float halfWidth = halfHeight * attachedCamera.aspect;
            targetPosition.x = Mathf.Clamp(
                targetPosition.x,
                backgroundMin.x + halfWidth,
                backgroundMax.x - halfWidth
            );
            targetPosition.y = Mathf.Clamp(
                targetPosition.y,
                backgroundMin.y + halfHeight,
                backgroundMax.y - halfHeight
            );
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}