using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
[SelectionBase]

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
    [SerializeField] private float jumpCutMultiplier;
    [SerializeField] private float jumpCutGravityMultiplier = 2f;
    [SerializeField] private float fallingCooldown;
    [SerializeField] private float fallingTime;
    
    [Space(30)] [Header("Miscellaneous parameters")]
    [SerializeField] private float gravity;
    [SerializeField] private float stunTime;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float jumpBufferTime;
    [Range(0, 1)][SerializeField] private float waterSpeedPenalty;
    [SerializeField] private float wetTime;
    [SerializeField] private SpriteRenderer[] srs;
    private BoxCollider2D boxCollider2D;
    private SpriteRenderer spriteRenderer;
    
    [Space(30)] [Header("Ground check parameters")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private Transform[] groundCheckPoints;
    
    [Space(30)] [Header("Wall check parameters")]
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallCheckRadius;
    [SerializeField] private Transform wallCheckPoint;
    [SerializeField] private float wallCheckCooldown;
    [SerializeField] private float wallCheckTime;
    [SerializeField] private bool wallSnapped;

    [Space(30)] [Header("Particles parameters")]
    [SerializeField] private ParticleSystem flipParticles;
    [SerializeField] private ParticleSystem wallJumpParticles;
    public ParticleSystem waterParticles;
    [SerializeField] private ParticleSystem walkingParticles;
    [SerializeField] private ParticleSystem jumpParticles;
    [SerializeField] private ParticleSystem landingParticles;
    [SerializeField] private ParticleSystem stunParticles;
    [SerializeField] private ParticleSystem[] effectParticles;

    [Space(30)] [Header("Mosquito Settings")] 
    [SerializeField] private float buffDebuffTime;
    [SerializeField] private float jumpBoostValue;
    [SerializeField] private float poisonSlowValue;

    [Space(30)] [Header("Ne touches pas au miel...")] 
    [SerializeField] private TongueController TongueController;
    
    private int playerIndex;
    private PlayerInput playerInput;
    public Vector2 Move { get; private set; }
    private int facingDirection = 1;
    public bool isStunned;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool isWet;
    private bool wasGrounded;
    private float wallStickTimer;
    private float stunCharge;
    private float stunRemaining;
    private float hitTimer = 0.3f;
    private Coroutine hitCoroutine;
    private float buffDebuffTimer;
    private string currentBuff;
    private bool isBuffed;
    public bool particlesCanBeSpawned = true;
    public bool isInvincible;
    public bool isTonguePulled;
    private UIFollowPlayer stunImage;
    private Image stunFillImage;
    public bool hasBeenHit;
    private bool isJumpHeld;
    
    public Rigidbody2D rb { get; private set; }
    private Animator anim;
    
    private bool isGrounded
    { 
        
        get
        {
            {
                foreach (Transform point in groundCheckPoints)
                {
                    if (Physics2D.OverlapCircle(point.position, groundCheckRadius, groundLayer) && !anim.GetBool("IsStickingToWall"))
                        return true;
                }
            }

            return false;
        }
    }

    private bool canWallJump => Physics2D.OverlapCircle(wallCheckPoint.position, wallCheckRadius, wallLayer) && !isGrounded;

    private float currentSpeed => isWet ? moveSpeed * waterSpeedPenalty : moveSpeed;

    public int PlayerIndex => playerIndex;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        rb.gravityScale = gravity;
        playerIndex = playerInput.playerIndex;
    }
    
    private void Update()
    {
        if (anim.GetBool("IsStickingToWall") && wallCheckCooldown <= 0) SnapToWall();
        if (anim.GetBool("IsStickingToWall") && wallCheckCooldown <= 0) wallCheckCooldown = wallCheckTime;
        if (anim.GetBool("IsFalling") && fallingCooldown <= 0) fallingCooldown = fallingTime;
        if (fallingCooldown > 0) fallingCooldown -= Time.deltaTime;
        if (wallCheckCooldown > 0) wallCheckCooldown -= Time.deltaTime;
        if (isGrounded && rb.linearVelocity.y <= 0.01f) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;
        UpdateStun();
        UpdateStunUI();

        if (isTonguePulled) TryRegisterHit();

        if (Move.x != 0 && (int)Mathf.Sign(Move.x) != facingDirection && !isStunned && isGrounded) 
            Flip();
        
        if (isGrounded && !wasGrounded && rb.linearVelocity.y <= 0.01f && particlesCanBeSpawned)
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
        if (!isJumpHeld && rb.linearVelocity.y > 0f)
            rb.AddForce(Vector2.down * gravity * (jumpCutGravityMultiplier - 1f));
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
        bool shouldPlay = Mathf.Abs(rb.linearVelocity.x) > 0.01f && isGrounded && particlesCanBeSpawned;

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

    private void SnapToWall()
    {
        transform.Translate(Vector3.forward);
        wallSnapped = true;
    }

    private void UpdateAnimator()
    {
        anim.SetFloat("Speed", Mathf.Clamp01(Mathf.Abs(rb.linearVelocity.x) / moveSpeed));
        anim.SetBool("IsWalking", Mathf.Abs(rb.linearVelocity.x) > 0.1f && isGrounded);
        anim.SetBool("IsFalling", rb.linearVelocity.y <= -0.01f && !isGrounded && wallCheckCooldown <= 0 && fallingCooldown <= 0);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsStunned", isStunned);
        anim.SetBool("IsJumping", rb.linearVelocity.y >= 0.01f);
        anim.SetBool("IsStickingToWall", canWallJump);
        anim.SetBool("IsIdle", rb.linearVelocity == Vector2.zero && isGrounded);
    }
    
    private void OnMove(InputValue value)
    {
        Move = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (isStunned) return;

        isJumpHeld = value.isPressed;

        if (value.isPressed)
            jumpBufferTimer = jumpBufferTime;
    }
    
    private void Flip()
    {
        if (GameManager.instance.gameMangerState is not GameManager.GameState.Playing) return;
        if (isGrounded && particlesCanBeSpawned) flipParticles.Play();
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
        else if (coyoteTimer >= 0f)
        {
            Jump();
        }
    }
    
    private void Jump()
    {
        if (particlesCanBeSpawned) jumpParticles.Play();
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void WallJump()
    {
        if (particlesCanBeSpawned) wallJumpParticles.Play();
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
        foreach (SpriteRenderer sr in srs)
            sr.material.color = Color.cornflowerBlue;
        yield return new WaitForSeconds(wetTime);
        foreach (SpriteRenderer sr in srs)
            sr.material.color = Color.white;
        isWet = false;
    }

    private void UpdateStun()
    {
        if (!isStunned) return;

        stunRemaining -= Time.deltaTime;

        if (stunRemaining <= 0f)
            EndStun();
    }

    private void AddStunCharge(float amount)
    {
        if (isStunned) return;

        stunCharge += amount;

        if (stunCharge >= stunTime)
            StartStun();
    }

    private void StartStun()
    {
        isStunned = true;
        stunParticles.Play();
        stunRemaining = stunTime;
        stunCharge = 0f;
    }

    private void EndStun()
    {
        isStunned = false;
        stunRemaining = 0f;
    }

    private void UpdateStunUI()
    {
        if (stunFillImage == null || stunTime <= 0f) return;

        float fillAmount = isStunned ? stunRemaining / stunTime : stunCharge / stunTime;
        stunFillImage.fillAmount = Mathf.Clamp01(fillAmount);
    }

    private void TryRegisterHit()
    {
        if (hitCoroutine != null || isStunned) return;
        hitCoroutine = StartCoroutine(HitCoroutine());
    }

    private IEnumerator HitCoroutine()
    {
        hasBeenHit = true;
        AddStunCharge(Mathf.Lerp(stunCharge, stunTime, 0.2f))/*((stunTime / 3f) + 0.01f)*/;
        yield return new WaitForSeconds(hitTimer);
        hasBeenHit = false;
        hitCoroutine = null;
    }

    public void ApplyBuffs(MosquitoScript.EffectType effect)
    {
        if (isBuffed) return;
        isBuffed = true;
        buffDebuffTimer = buffDebuffTime;

        switch (effect)
        {
            case MosquitoScript.EffectType.Invincibility:
                isInvincible = true;
                currentBuff = "invincibility";
                effectParticles[0].Play();
                foreach (SpriteRenderer sr in srs) sr.material.color = Color.yellow;
                break;

            case MosquitoScript.EffectType.Jump:
                jumpForce += jumpBoostValue;
                currentBuff = "jumpboost";
                effectParticles[1].Play();
                foreach (SpriteRenderer sr in srs) sr.material.color = Color.lightGreen;
                break;

            case MosquitoScript.EffectType.Poison:
                moveSpeed -= poisonSlowValue;
                currentBuff = "poison";
                effectParticles[2].Play();
                foreach (SpriteRenderer sr in srs) sr.material.color = Color.mediumPurple;
                break;
            case MosquitoScript.EffectType.Sticky:
                TongueController.canStickToWalls = true;
                currentBuff = "sticky";
                effectParticles[3].Play();
                foreach (SpriteRenderer sr in srs) sr.material.color = Color.darkGreen;
                break;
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
                effectParticles[0].Stop();
                break;

            case "jumpboost":
                jumpForce -= jumpBoostValue;
                effectParticles[1].Stop();
                break;

            case "poison":
                moveSpeed += poisonSlowValue;
                effectParticles[2].Stop();
                break;
            case "sticky":
                TongueController.canStickToWalls = false;
                effectParticles[3].Stop();
                break;
        }

        foreach (SpriteRenderer sr in srs) sr.material.color = Color.white;
        isBuffed = false;
        currentBuff = null;
    }

    public void AssignStunBar(UIFollowPlayer bar)
    {
        stunImage = bar;
    
        if (stunImage != null)
        {
            stunFillImage = stunImage.FillImage;
        }
    }
    
    public void SetTonguePulled(bool pulled)
    {
        isTonguePulled = pulled;
    }
}