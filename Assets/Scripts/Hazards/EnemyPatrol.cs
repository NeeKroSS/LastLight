using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Tooltip("Patrol limits relative to start position (X axis).")]
    [SerializeField] private float leftOffset = -3f;
    [SerializeField] private float rightOffset = 3f;
    [SerializeField] private bool overrideSpeed;
    [SerializeField, Min(0f)] private float speed = 2f;
    [SerializeField, Min(0f)] private float pauseAtEnds = 0.4f;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField, Min(0.02f)] private float frameTime = 0.15f;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private float startX;
    private float direction = 1f;
    private float pauseUntil;
    private float animTime;

    private float Speed => overrideSpeed ? speed : GameBalance.Instance.enemyPatrolSpeed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        spriteRenderer = GetComponent<SpriteRenderer>();
        startX = body.position.x;
    }

    private void FixedUpdate()
    {
        Vector2 position = body.position;

        if (Time.time >= pauseUntil)
        {
            position.x += direction * Speed * Time.fixedDeltaTime;
            float left = startX + leftOffset;
            float right = startX + rightOffset;

            if (position.x >= right || position.x <= left)
            {
                position.x = Mathf.Clamp(position.x, left, right);
                direction = -direction;
                pauseUntil = Time.time + pauseAtEnds;
            }

            animTime += Time.fixedDeltaTime;
        }

        body.MovePosition(position);

        if (spriteRenderer == null) return;
        spriteRenderer.flipX = direction < 0f;
        if (walkFrames != null && walkFrames.Length > 0)
        {
            int frame = Mathf.FloorToInt(animTime / frameTime) % walkFrames.Length;
            if (walkFrames[frame] != null) spriteRenderer.sprite = walkFrames[frame];
        }
    }

    private void OnDrawGizmosSelected()
    {
        float baseX = Application.isPlaying ? startX : transform.position.x;
        Vector3 a = new Vector3(baseX + leftOffset, transform.position.y);
        Vector3 b = new Vector3(baseX + rightOffset, transform.position.y);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireSphere(a, 0.15f);
        Gizmos.DrawWireSphere(b, 0.15f);
    }
}
