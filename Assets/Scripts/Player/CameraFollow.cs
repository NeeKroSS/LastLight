using UnityEngine;
using UnityEngine.Rendering.Universal;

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
    private Vector3 smoothedPosition;
    private Camera attachedCamera;
    private PixelPerfectCamera pixelCamera;
    private float baseSize;

    private void Awake()
    {
        attachedCamera = GetComponent<Camera>();
        pixelCamera = GetComponent<PixelPerfectCamera>();
        baseSize = pixelCamera != null
            ? pixelCamera.refResolutionY / (2f * pixelCamera.assetsPPU)
            : attachedCamera.orthographicSize;
        ScreenFx.Reset();
    }

    private void Start()
    {
        if (target != null)
            smoothedPosition = ClampToBounds(TargetPosition());
        else
            smoothedPosition = transform.position;

        transform.position = smoothedPosition;
    }

    private void LateUpdate()
    {
        // Pixel Perfect Camera owns the size; it is switched off only for zoom effects.
        bool zooming = Mathf.Abs(ScreenFx.Zoom - 1f) > 0.001f;
        if (pixelCamera != null && pixelCamera.enabled == zooming)
            pixelCamera.enabled = !zooming;
        if (pixelCamera == null || zooming)
            attachedCamera.orthographicSize = baseSize * ScreenFx.Zoom;

        if (target != null)
        {
            smoothedPosition = Vector3.SmoothDamp(
                smoothedPosition,
                ClampToBounds(TargetPosition()),
                ref velocity,
                smoothTime
            );
        }

        transform.position = smoothedPosition + ScreenFx.ShakeOffset;
    }

    private Vector3 TargetPosition()
    {
        return new Vector3(
            target.position.x + offset.x,
            followVerticalMovement ? target.position.y + offset.y : fixedCameraY,
            transform.position.z
        );
    }

    private Vector3 ClampToBounds(Vector3 targetPosition)
    {
        if (attachedCamera == null || !attachedCamera.orthographic)
            return targetPosition;

        float halfHeight = attachedCamera.orthographicSize;
        float halfWidth = halfHeight * attachedCamera.aspect;
        targetPosition.x = Mathf.Clamp(
            targetPosition.x,
            backgroundMin.x + halfWidth,
            Mathf.Max(backgroundMin.x + halfWidth, backgroundMax.x - halfWidth)
        );
        targetPosition.y = Mathf.Clamp(
            targetPosition.y,
            backgroundMin.y + halfHeight,
            Mathf.Max(backgroundMin.y + halfHeight, backgroundMax.y - halfHeight)
        );
        return targetPosition;
    }
}
