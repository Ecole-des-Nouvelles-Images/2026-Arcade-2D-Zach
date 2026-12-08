using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement parameters")] 
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float acceleration;
    [SerializeField] private float airborneAcceleration;
    [SerializeField] private float wallJumpForce;
    [SerializeField] private float maxFallSpeed;
    [SerializeField] private float wallStickTime;
    
    [Space(30)] [Header("Miscellaneous parameters")]
    [SerializeField] private float gravity;
    [SerializeField] private float stunTimer;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float jumpBufferTime;
    [Range(0, 1)][SerializeField] private float waterSpeedPenalty;
    [SerializeField] private float wetTime;
    
    [Space(30)] [Header("Ground check parameters")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private Transform[] groundCheckPoints; // uses multiple points for accuracy, whereas wall checking only has one point
    
    [Space(30)] [Header("Wall check parameters")] // checks the Ground layer also, might be subject to change. if wall jumping breaks, this is most likely the culprit
    [SerializeField] private float wallCheckRadius;
    [SerializeField] private Transform wallCheckPoint;
    
    [Space(30)] [Header("Particles parameters")]
    [SerializeField] private ParticleSystem flipParticles;
    [SerializeField] private ParticleSystem wallJumpParticles;
    public ParticleSystem waterParticles;
    [SerializeField] private ParticleSystem walkingParticles;
    [SerializeField] private ParticleSystem jumpParticles;
    [SerializeField] private ParticleSystem landingParticles;

    private Vector2 Move;
    private float currentSpeed;
    private int facingDirection = 1;
    private bool isStunned;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool isWet;
    private bool wasGrounded;
    private float wallStickTimer;
    private bool stickingToWall => canWallJump;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    
    private bool isGrounded
    { 
        get
        {
            foreach (Transform point in groundCheckPoints)
            {
                if (Physics2D.OverlapCircle(point.position, groundCheckRadius, groundLayer))
                    return true;
            }
            return false;
        }
    }

    private bool canWallJump => Physics2D.OverlapCircle(wallCheckPoint.position, wallCheckRadius, groundLayer) && !isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        rb.gravityScale = gravity;
        currentSpeed = moveSpeed;
    }
    
    private void Update()
    {
        if (isGrounded && rb.linearVelocity.y <= 0.01f) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;
        if (Move.x != 0 && (int)Mathf.Sign(Move.x) != facingDirection && !isStunned && isGrounded) Flip();
        if (rb.linearVelocity.y <= maxFallSpeed) rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
        if (Mathf.Abs(rb.linearVelocity.x) > 0.01f && isGrounded && !walkingParticles.isPlaying) walkingParticles.Play(); else if (rb.linearVelocity.x == 0f || !isGrounded) walkingParticles.Stop();
        if (isGrounded && !wasGrounded)
        {
            landingParticles.Play();
            anim.SetTrigger("HasLanded");
        }
        if (stickingToWall) wallStickTimer -= Time.deltaTime;
        else if (!stickingToWall) wallStickTimer = wallStickTime;
        if (stickingToWall && wallStickTimer > 0f) rb.linearVelocity = new Vector2(rb.linearVelocityX, 0);

        UpdateAnimator();
    }

    private void LateUpdate()
    {
        wasGrounded = isGrounded;
    }

    private void FixedUpdate()
    {
        if (isStunned)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }
        
        float desiredAcceleration = isGrounded ? acceleration : airborneAcceleration;
        float newXVelocity = Mathf.MoveTowards(rb.linearVelocity.x, Move.x * currentSpeed, desiredAcceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newXVelocity, rb.linearVelocity.y);
        HandleJump();

    }

    private void UpdateAnimator()
    {
        anim.SetFloat("Speed", Mathf.Clamp01(rb.linearVelocity.x / moveSpeed));
        anim.SetBool("IsWalking", Mathf.Abs(rb.linearVelocity.x) > 0.1f && isGrounded);
        anim.SetBool("IsFalling", rb.linearVelocity.y <= -0.01f && !isGrounded);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsStunned", isStunned);
        anim.SetBool("IsJumping", rb.linearVelocity.y >= 0.01f && !isGrounded);
        anim.SetBool("IsStickingToWall", stickingToWall);
    }
    
    private void OnMove(InputValue value)
    {
        Move = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (!value.isPressed || isStunned) return;
        jumpBufferTimer = jumpBufferTime;
    }
    
    private void Flip()
    {
        if (isGrounded) flipParticles.Play();
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
        facingDirection *= -1;
    }

    private void HandleJump()
    {
        if (jumpBufferTimer <= 0f) return;

        if (canWallJump)
        {
            WallJump();
        }
        else if (!canWallJump && coyoteTimer >= 0f)
        {
            Jump();
        }
    }
    
    private void Jump()
    {
        jumpParticles.Play();
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void WallJump()
    {
        wallJumpParticles.Play();
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        rb.linearVelocity = Vector2.zero;
        Flip();
        rb.AddForce(new Vector2(facingDirection * wallJumpForce, jumpForce), ForceMode2D.Impulse);
    }
    
    public void GetStunned()
    {
        if (isStunned) return;
        jumpBufferTimer = 0f;
        StartCoroutine(Stun());
    }
    
    private IEnumerator Stun()
    {
        isStunned = true;
        yield return new WaitForSeconds(stunTimer);
        isStunned = false;
    }
    
    public void GetWet()
    {
        if (isWet) return;
        StartCoroutine(Wet());
    }

    private IEnumerator Wet()
    {
       isWet = true;
       sr.material.color = Color.cornflowerBlue;
       currentSpeed *= waterSpeedPenalty;
       yield return new WaitForSeconds(wetTime);
       sr.material.color = Color.white;
       currentSpeed = moveSpeed;
       isWet = false;
    }
    
    
}
