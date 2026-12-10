using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement parameters")] 
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float acceleration;
    [SerializeField] private float airborneAcceleration;
    [SerializeField] private float wallJumpForce;
    [SerializeField] private float maxSpeedX;
    [SerializeField] private float maxSpeedY;
    [SerializeField] private float wallStickTime;
    
    [Space(30)] [Header("Miscellaneous parameters")]
    [SerializeField] private float gravity;
    [SerializeField] private float stunTime;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float jumpBufferTime;
    [Range(0, 1)][SerializeField] private float waterSpeedPenalty;
    [SerializeField] private float wetTime;
    [SerializeField] private Image stunImage;
    
    [Space(30)] [Header("Ground check parameters")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private Transform[] groundCheckPoints; // uses multiple points for accuracy, whereas wall checking only has one point
    
    [Space(30)] [Header("Wall check parameters")]
    [SerializeField] private LayerMask wallLayer;// checks the Ground layer also, might be subject to change. if wall jumping breaks, this is most likely the culprit
    [SerializeField] private float wallCheckRadius;
    [SerializeField] private Transform wallCheckPoint;
    
    [Space(30)] [Header("Particles parameters")]
    [SerializeField] private ParticleSystem flipParticles;
    [SerializeField] private ParticleSystem wallJumpParticles;
    public ParticleSystem waterParticles;
    [SerializeField] private ParticleSystem walkingParticles;
    [SerializeField] private ParticleSystem jumpParticles;
    [SerializeField] private ParticleSystem landingParticles;

    [Space(30)] [Header("Mosquito Settings")] 
    [SerializeField] private float buffDebuffTime;
    [SerializeField] private float jumpBoostValue;
    [SerializeField] private float poisonSlowValue;

    [Space(30)] [Header("Ne touches pas au miel...")] 
    [SerializeField] private TongueController TongueController;

    private Vector2 Move;
    private int facingDirection = 1;
    private bool isStunned;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool isWet;
    private bool wasGrounded;
    private float wallStickTimer;
    private float stunTimer;
    private float hitTimer = 0.3f; // so the player isn't instantly put into stun after getting hit
    private bool gotHit;
    private float buffDebuffTimer;
    private string currentBuff;
    private bool isBuffed;
    public bool isInvincible;
    public bool isTonguePulled;
    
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

    private bool canWallJump => Physics2D.OverlapCircle(wallCheckPoint.position, wallCheckRadius, wallLayer) && !isGrounded;

    private float currentSpeed => isWet ? moveSpeed * waterSpeedPenalty : moveSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        rb.gravityScale = gravity;
        if (stunImage == null)
        {
            stunImage = GameObject.FindGameObjectWithTag("P2Image").GetComponent<Image>();
        }
    }
    
    private void Update()
    {
        if (isBuffed) buffDebuffTimer -= Time.deltaTime;
        if (isGrounded && rb.linearVelocity.y <= 0.01f) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;

        if (isTonguePulled)
        {
            StartCoroutine(HitCoroutine());
        }

        if (stunTimer >= stunTime)
        {
            isStunned = true;
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
            {
                isStunned = false;
            }
        }
        
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
            {
                isStunned = false;
            }
        }
        
        stunImage.fillAmount = stunTimer / stunTime;
        
        if (Move.x != 0 && (int)Mathf.Sign(Move.x) != facingDirection && !isStunned && isGrounded) 
            Flip();
        
        if (isGrounded && !wasGrounded && rb.linearVelocity.y <= 0.01f)
        {
            landingParticles.Play();
            anim.SetTrigger("HasLanded");
        }
        StickToWall();
        UpdateWalkingParticles();
        if (anim != null) UpdateAnimator();
        LimitSpeed();
        GetRidOfBuffs(currentBuff);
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

        if (TongueController != null && TongueController.IsGrappling) return;
        
        float desiredAcceleration = isGrounded ? acceleration : airborneAcceleration;
        float newXVelocity = Mathf.MoveTowards(rb.linearVelocity.x, Move.x * currentSpeed, desiredAcceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newXVelocity, rb.linearVelocity.y);
        HandleJump();

    }

    private void LimitSpeed()
    {
        if (rb.linearVelocity.x >= maxSpeedX)
            rb.linearVelocity = new Vector2(maxSpeedX, rb.linearVelocity.y);
        else if (rb.linearVelocity.x <= -maxSpeedX)
            rb.linearVelocity = new Vector2(-maxSpeedX, rb.linearVelocity.y);
        if (rb.linearVelocity.y >= maxSpeedY)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxSpeedY);
        else if (rb.linearVelocity.y <= -maxSpeedY)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxSpeedY);
    }
    
    private void UpdateWalkingParticles()
    {
        bool shouldPlay = Mathf.Abs(rb.linearVelocity.x) > 0.01f && isGrounded;

        if (shouldPlay && !walkingParticles.isPlaying)
            walkingParticles.Play();
        else if (!shouldPlay && walkingParticles.isPlaying)
            walkingParticles.Stop();
    }

    private void StickToWall()
    {
        if (TongueController != null && TongueController.IsGrappling) return;
        if (canWallJump) wallStickTimer -= Time.deltaTime;
        else wallStickTimer = wallStickTime;

        if (canWallJump && wallStickTimer > 0f && rb.linearVelocity.y < 4f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
    }

    
    private void UpdateAnimator()
    {
        anim.SetFloat("Speed", Mathf.Clamp01(Mathf.Abs(rb.linearVelocity.x) / moveSpeed));
        anim.SetBool("IsWalking", Mathf.Abs(rb.linearVelocity.x) > 0.1f && isGrounded);
        anim.SetBool("IsFalling", rb.linearVelocity.y <= -0.01f && !isGrounded);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsStunned", isStunned);
        anim.SetBool("IsJumping", rb.linearVelocity.y >= 0.01f && !isGrounded);
        anim.SetBool("IsStickingToWall", canWallJump);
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
    
    public void GetWet()
    {
        if (isWet) return;
        StartCoroutine(Wet());
    }


    private IEnumerator Wet()
    {
       isWet = true;
       sr.material.color = Color.cornflowerBlue;
       yield return new WaitForSeconds(wetTime);
       sr.material.color = Color.white;
       isWet = false;
    }

    private IEnumerator HitCoroutine()
    {
        if (gotHit || isStunned) yield break;
        gotHit = true;
        stunTimer += (stunTime / 3) + 0.01f;
        yield return new WaitForSeconds(hitTimer);
        gotHit = false;
    }

    public void ApplyBuffs(string effect)
    {
        if (isBuffed) return;
        isBuffed = true;
        buffDebuffTimer = buffDebuffTime;
        if (effect == "invincibility")
        {
            isInvincible = true;
            currentBuff = "invincibility";
        }

        if (effect == "jumpboost")
        {
            jumpForce += jumpBoostValue;
            currentBuff = "jumpboost";
        }

        if (effect == "poison")
        {
            moveSpeed -= poisonSlowValue;
            currentBuff = "poison";
        }

    }

    private void GetRidOfBuffs(string effect)
    {
        if (!isBuffed) return;
        buffDebuffTimer -= Time.deltaTime;
        if (buffDebuffTimer > 0f) return;
        switch (effect)
        {
            case "invincibility":
                isInvincible = false;
                isBuffed = false;
                break;
            case "jumpboost":
                jumpForce -= jumpBoostValue;
                isBuffed = false;
                break;
            case "poison":
                moveSpeed += poisonSlowValue;
                isBuffed = false;
                break;
        }
    }
    
    public void SetTonguePulled(bool pulled)
    {
        isTonguePulled = pulled;
    }
}
