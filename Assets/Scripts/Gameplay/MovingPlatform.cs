using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector2 travel = new Vector2(0f, 1.25f);
    [SerializeField, Min(0.5f)] private float period = 3.4f;
    [Tooltip("Phase offset (0-1) so machines don't move in sync.")]
    [SerializeField, Range(0f, 1f)] private float phaseOffset;

    public Vector2 Velocity { get; private set; }

    private Rigidbody2D body;
    private Vector2 startPosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        startPosition = body.position;
    }

    private void FixedUpdate()
    {
        float phase = Mathf.PingPong(Time.timeSinceLevelLoad * 2f / period + phaseOffset * 2f, 1f);
        phase = phase * phase * (3f - 2f * phase);
        Vector2 target = startPosition + travel * phase;
        Velocity = (target - body.position) / Time.fixedDeltaTime;
        body.MovePosition(target);
    }
}
