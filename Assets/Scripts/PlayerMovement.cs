using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private const int JumpFrameCount = 7;
    private const int WalkFrameCount = 8;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpSpeed = 10.5f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Visuals")]
    [SerializeField, Min(0.01f)] private float jumpFrameDuration = 0.08f;
    [SerializeField, Min(0.01f)] private float walkFrameDuration = 0.2f;

    private Rigidbody2D rb;
    private SpriteRenderer playerSprite;
    private Sprite idleFrontSprite;
    private Sprite idleEastSprite;
    private Sprite idleWestSprite;
    private Sprite[] jumpEastFrames;
    private Sprite[] walkEastFrames;
    private float moveDirection;
    private float facingDirection = 1f;
    private float jumpAnimationTime;
    private float walkAnimationTime;
    private bool jumpRequested;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        LoadVisuals();
    }

    private void LoadVisuals()
    {
        idleFrontSprite = Resources.Load<Sprite>("Player/Idle/south");
        idleEastSprite = Resources.Load<Sprite>("Player/Idle/east");
        idleWestSprite = Resources.Load<Sprite>("Player/Idle/west");

        jumpEastFrames = new Sprite[JumpFrameCount];
        for (int i = 0; i < jumpEastFrames.Length; i++)
        {
            jumpEastFrames[i] = Resources.Load<Sprite>(
                $"Player/JumpEast/frame_{i:00}"
            );
        }

        walkEastFrames = new Sprite[WalkFrameCount];
        for (int i = 0; i < walkEastFrames.Length; i++)
        {
            walkEastFrames[i] = Resources.Load<Sprite>(
                $"Player/WalkEast/frame_{i:00}"
            );
        }

        if (playerSprite == null)
            Debug.LogWarning("Player SpriteRenderer is missing.", this);

        if (idleFrontSprite == null || idleEastSprite == null || idleWestSprite == null)
            Debug.LogWarning("Player idle sprites could not be loaded from Resources.", this);

        for (int i = 0; i < jumpEastFrames.Length; i++)
        {
            if (jumpEastFrames[i] == null)
            {
                Debug.LogWarning($"Jump frame {i} could not be loaded from Resources.", this);
                break;
            }
        }

        for (int i = 0; i < walkEastFrames.Length; i++)
        {
            if (walkEastFrames[i] == null)
            {
                Debug.LogWarning($"Walk frame {i} could not be loaded from Resources.", this);
                break;
            }
        }
    }

    public void OnMove(InputValue value)
    {
        moveDirection = value.Get<Vector2>().x;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
            jumpRequested = true;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveDirection * moveSpeed,
            rb.linearVelocity.y
        );

        if (Mathf.Abs(moveDirection) > 0.01f)
            facingDirection = Mathf.Sign(moveDirection);

        bool isGrounded = groundCheck != null &&
            Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );

        bool jumpStarted = jumpRequested && isGrounded;
        if (jumpStarted)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpSpeed
            );
            jumpAnimationTime = 0f;
            walkAnimationTime = 0f;
        }

        jumpRequested = false;

        if (playerSprite == null)
            return;

        if (isGrounded && !jumpStarted)
        {
            if (Mathf.Abs(moveDirection) > 0.01f)
                ShowWalkingSprite();
            else
            {
                walkAnimationTime = 0f;
                ShowGroundedSprite();
            }
        }
        else
        {
            ShowJumpSprite(jumpStarted);
        }
    }

    private void ShowGroundedSprite()
    {
        playerSprite.flipX = false;

        if (idleFrontSprite != null)
            playerSprite.sprite = idleFrontSprite;
    }

    private void ShowWalkingSprite()
    {
        if (walkEastFrames == null || walkEastFrames.Length == 0 || walkEastFrames[0] == null)
        {
            Sprite sideSprite = facingDirection > 0f
                ? idleEastSprite
                : idleWestSprite;

            if (sideSprite != null)
                playerSprite.sprite = sideSprite;

            playerSprite.flipX = false;
            return;
        }

        walkAnimationTime += Time.fixedDeltaTime;
        int frameIndex = Mathf.FloorToInt(walkAnimationTime / walkFrameDuration)
            % walkEastFrames.Length;
        Sprite frame = walkEastFrames[frameIndex];

        if (frame != null)
            playerSprite.sprite = frame;

        playerSprite.flipX = facingDirection < 0f;
    }

    private void ShowJumpSprite(bool jumpStarted)
    {
        if (jumpEastFrames == null || jumpEastFrames.Length == 0 || jumpEastFrames[0] == null)
        {
            if (Mathf.Abs(moveDirection) > 0.01f)
                ShowWalkingSprite();
            else
                ShowGroundedSprite();
            return;
        }

        if (!jumpStarted)
            jumpAnimationTime += Time.fixedDeltaTime;

        int frameIndex = Mathf.Min(
            Mathf.FloorToInt(jumpAnimationTime / jumpFrameDuration),
            jumpEastFrames.Length - 1
        );

        Sprite frame = jumpEastFrames[frameIndex];
        if (frame != null)
        {
            playerSprite.sprite = frame;
            playerSprite.flipX = facingDirection < 0f;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}