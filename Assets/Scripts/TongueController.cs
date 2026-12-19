using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TongueController : MonoBehaviour
{
    [Header("Tongue parameters")]
    [SerializeField] private Transform tongueOrigin;
    [SerializeField] private LineRenderer tongueRenderer;
    [SerializeField] private float tongueRange;
    [SerializeField] private float extensionSpeed;
    [SerializeField] private float retractionSpeed;
    [SerializeField] private float tongueRadius;
    [SerializeField] private float aimDeadzone;
    [SerializeField] private float tongueStartOffset;
    [SerializeField] private float playerPullInDistance;
    [SerializeField] private float lotusPullInDistance;
    [SerializeField] private LayerMask tongueHitLayers;
    [SerializeField] private LayerMask lotusHitLayer;
    [SerializeField] private float stickTimeLimit;
    [SerializeField] private float minimumPlayerGrabTime = 0.15f;
    public bool canStickToWalls = false;
    [SerializeField] private float forcedPullTime;
    [SerializeField] private float forcedPullSpeed;
    [SerializeField] private ParticleSystem hitParticlesPrefab;

    [Space(30)] [Header("Grappling parameters")]
    [SerializeField] private float grappleDistance;
    [SerializeField] private float grappleFrequency;
    [SerializeField] private float grappleDamping;
    [SerializeField] private float lotusGrappleFrequencyBonus;
    [SerializeField] private float mosquitoPullDistance;

    [Space(30)] [Header("Arrow parameters")]
    [SerializeField] private Transform aimArrow;
    [SerializeField] private SpriteRenderer aimArrowRenderer;
    [SerializeField] private float arrowRadius;
    
    [Space(30)] [Header("Head parameters")]
    [SerializeField] private Transform frogHead;
    [SerializeField] private SpriteRenderer frogHeadRenderer;
    [SerializeField] private Animator frogHeadAnimator;
    [SerializeField, Range(0f, 180f)] private float maxHeadAngle;

    private float desiredGrappleFrequency;
    private SpringJoint2D grappleJoint;
    private SpringJoint2D victimJoint;
    private PlayerController grabbedPlayer;
    private PlayerController parentPlayer;
    private MosquitoScript grabbedMosquito;
    private FlyScript grabbedFly;
    private GameObject grabbedLotus;
    private PlayerInput playerInput;
    private InputAction tongueAction;
    private InputAction aimAction;
    private Vector2 lastAimDirection = Vector2.right;
    private float stickTimer;
    private bool isGrabbingMosquito;
    private bool isGrabbingFly;
    private float playerGrabTimer;
    private float forcedPullTimer;
    private bool hasInstantiatedParticles = false;
    public bool IsGrappling => grappleJoint != null;

    private enum TongueState
    {
        Idle,
        Extending,
        Attached,
        Retracting
    }

    private TongueState tongueState = TongueState.Idle;

    private Rigidbody2D rb;
    private Vector2 tongueDirection;
    private Vector2 tongueEndPosition;
    private Transform attachedTransform;
    private Vector2 attachedLocalPoint;

    private void OnEnable()
    {
        tongueAction.performed += OnTonguePressed;
        tongueAction.canceled += OnTongueReleased;
    }

    private void OnDisable()
    {
        tongueAction.performed -= OnTonguePressed;
        tongueAction.canceled -= OnTongueReleased;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        parentPlayer = GetComponent<PlayerController>();

        tongueAction = playerInput.actions["Tongue"];
        aimAction = playerInput.actions["Aim"];

        tongueRenderer.useWorldSpace = true;
        tongueRenderer.positionCount = 2;
        tongueRenderer.enabled = false;
    }

    private void Start()
    {
        stickTimer = stickTimeLimit;
    }

    public void SetTongueButton(bool isPressed, Vector2 aimInput)
    {
        if (isPressed)
        {
            if (tongueState != TongueState.Idle || parentPlayer.isStunned) return;
            tongueDirection = aimInput.magnitude >= aimDeadzone ? aimInput.normalized : lastAimDirection;
            tongueEndPosition = (Vector2)tongueOrigin.position + tongueDirection * tongueStartOffset;
            tongueRenderer.enabled = true;
            tongueState = TongueState.Extending;
        }
        else
        {
            if (tongueState != TongueState.Idle && !isGrabbingMosquito && !isGrabbingFly)
                StartRetracting();
        }
    }

    private void Update()
    {
        if (tongueState == TongueState.Attached && (isGrabbingMosquito || isGrabbingFly) && attachedTransform == null)
            StartRetracting();
        if (tongueState == TongueState.Attached && grabbedPlayer != null && playerGrabTimer <= 0f && Vector2.Distance(rb.position, grabbedPlayer.transform.position) <= playerPullInDistance)
            StartRetracting();
        else if (tongueState == TongueState.Attached && grabbedLotus != null && Vector2.Distance(rb.position, grabbedLotus.transform.position) <= lotusPullInDistance)
            StartRetracting();
        if (tongueState == TongueState.Attached && isGrabbingFly && grabbedFly != null && Vector2.Distance(grabbedFly.transform.position, tongueOrigin.position) <= 0.15f)
            StartRetracting();
        
        if (tongueState == TongueState.Attached && stickTimer > 0)
            stickTimer -= Time.deltaTime;

        if (tongueState == TongueState.Attached && stickTimer <= 0 && !isGrabbingMosquito && !isGrabbingFly)
        {
            StartRetracting();
            stickTimer = stickTimeLimit;
        }
        else if (tongueState != TongueState.Attached) stickTimer = stickTimeLimit;

        switch (tongueState)
        {
            case TongueState.Extending:
                ExtendTongue();
                break;

            case TongueState.Retracting:
                RetractTongue();
                break;
        }

        Vector2 aim = aimAction.ReadValue<Vector2>();
        if (aim.magnitude >= aimDeadzone) lastAimDirection = aim.normalized;

        if (playerGrabTimer > 0f) playerGrabTimer -= Time.deltaTime;
        
        if (GameManager.instance.gameMangerState is GameManager.GameState.Playing)
        {
            if (aimArrow != null)
            {
                aimArrow.position = (Vector2)transform.position + lastAimDirection * arrowRadius;
                aimArrow.rotation = Quaternion.Euler(0f, 0f,
                    Mathf.Atan2(lastAimDirection.y, lastAimDirection.x) * Mathf.Rad2Deg);
                aimArrowRenderer.flipX = transform.lossyScale.x < 0f;
            }

            if (frogHead != null)
            {
                bool isParentFlipped = transform.lossyScale.x < 0f;
                Vector2 localAim = isParentFlipped
                    ? new Vector2(-lastAimDirection.x, lastAimDirection.y)
                    : lastAimDirection;
                float localAngle = Mathf.Atan2(localAim.y, localAim.x) * Mathf.Rad2Deg;
                float clampedAngle = Mathf.Clamp(localAngle, -maxHeadAngle, maxHeadAngle);
                frogHead.localRotation = Quaternion.Euler(0f, 0f, clampedAngle);
                frogHead.localScale = Vector3.one;
            }

            if (frogHeadAnimator != null)
            {
                bool isTongueActive = tongueState != TongueState.Idle;
                frogHeadAnimator.SetBool("HasMouthOpen", isTongueActive);
            }
        }
        
        if ((isGrabbingMosquito || isGrabbingFly) && attachedTransform != null)
        {
            forcedPullTimer -= Time.deltaTime;

            if (forcedPullTimer <= 0f)
            {
                Rigidbody2D targetRb = isGrabbingMosquito
                    ? grabbedMosquito.GetComponent<Rigidbody2D>()
                    : grabbedFly.GetComponent<Rigidbody2D>();

                if (targetRb != null)
                    targetRb.position = Vector2.MoveTowards( targetRb.position, tongueOrigin.position, forcedPullSpeed * Time.deltaTime);
            }
        }
    }

    private void ExtendTongue()
    {
        float remainingRange = tongueRange - Vector2.Distance(tongueOrigin.position, tongueEndPosition);

        float stepDistance = Mathf.Min(extensionSpeed * Time.deltaTime, remainingRange);
        
        if (stepDistance <= 0f)
        {
            StartRetracting();
            return;
        }

        Debug.DrawRay(tongueEndPosition, tongueDirection * stepDistance, Color.green);

        RaycastHit2D hit = FindTongueHit(stepDistance);

        if (hit.collider != null)
        {
            PlayerController targetPlayer = hit.collider.GetComponentInParent<PlayerController>();
            MosquitoScript targetMosquito = hit.collider.GetComponentInParent<MosquitoScript>();
            FlyScript targetFly = hit.collider.GetComponentInParent<FlyScript>();
            bool isLotus = hit.collider.CompareTag("Lotus");

            if (!canStickToWalls && !isLotus && targetPlayer == null && targetMosquito == null && targetFly == null)
            {
                StartRetracting();
                return;
            }

            if (isLotus)
            {
                var lotusScript = hit.collider.GetComponent<LotusScript>();
                lotusScript.isUsed = true;
            }

            desiredGrappleFrequency = isLotus ? grappleFrequency + lotusGrappleFrequencyBonus : grappleFrequency;
            tongueEndPosition = hit.point;
            attachedTransform = hit.collider.transform;
            attachedLocalPoint = targetMosquito != null || targetFly != null
                ? attachedTransform.InverseTransformPoint(hit.transform.position)
                : attachedTransform.InverseTransformPoint(hit.point);
            var instantiatedParticle = Instantiate(hitParticlesPrefab, hit.point, Quaternion.identity);
            StartCoroutine(CleanupParticles(instantiatedParticle));

            if (targetPlayer != null && targetPlayer != GetComponent<PlayerController>())
            {
                Rigidbody2D victimRb = targetPlayer.GetComponent<Rigidbody2D>();
                if (victimRb != null)
                {
                    if (targetPlayer.isInvincible)
                    {
                        StartRetracting();
                        return;
                    }
                    FlyScript stolenFly = FlyScript.TrySteal(targetPlayer, parentPlayer);

                    if (stolenFly != null)
                    {
                        Rigidbody2D flyRb = stolenFly.GetComponent<Rigidbody2D>();

                        if (flyRb != null)
                        {
                            stolenFly.ShowOnTongue(hit.point);

                            CreateVictimJoint(flyRb, hit.point, mosquitoPullDistance);

                            grabbedFly = stolenFly;
                            isGrabbingFly = true;
                            forcedPullTimer = forcedPullTime;

                            attachedTransform = stolenFly.transform;
                            attachedLocalPoint = Vector3.zero;
                            tongueEndPosition = hit.point;
                        }
                    }
                    else
                    {
                        playerGrabTimer = minimumPlayerGrabTime;
                        CreateVictimJoint(victimRb, hit.point, grappleDistance);
                        grabbedPlayer = targetPlayer;
                        grabbedPlayer.SetTonguePulled(true);
                    }
                }
            }
            else if (targetMosquito != null)
            {
                Rigidbody2D victimRb = targetMosquito.GetComponent<Rigidbody2D>();

                if (victimRb != null)
                {
                    forcedPullTimer = forcedPullTime;
                    CreateVictimJoint(victimRb, targetMosquito.transform.position, mosquitoPullDistance);
                    grabbedMosquito = targetMosquito;
                    grabbedMosquito.isTonguePulled = true;
                    if (targetMosquito.TryGetComponent(out MosquitoManager mosquitoManager)) mosquitoManager.SetGrabbed(true);
                    isGrabbingMosquito = true;
                }
            }
            else if (targetFly != null)
            {
                Rigidbody2D victimRb = targetFly.GetComponent<Rigidbody2D>();

                if (victimRb != null)
                {
                    if (targetFly.TryGetComponent(out FlyManager flyManager))
                        flyManager.SetGrabbed(true);
                    forcedPullTimer = forcedPullTime;
                    CreateVictimJoint(victimRb, hit.point, mosquitoPullDistance);
                    grabbedFly = targetFly;
                    isGrabbingFly = true;
                }
            }
            else
            {
                CreateGrappleJoint(hit);
            }

            tongueState = TongueState.Attached;
            return;
        }

        tongueEndPosition += tongueDirection * stepDistance;

        if (stepDistance >= remainingRange)
            StartRetracting();
    }

    private RaycastHit2D FindTongueHit(float distance)
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(tongueEndPosition, tongueRadius, tongueDirection, distance, tongueHitLayers);

        RaycastHit2D closestHit = default;
        float closestDistance = float.MaxValue;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null) continue;
            if (hit.collider.attachedRigidbody == rb) continue;
            if (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform)) continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestHit = hit;
            }
        }

        return closestHit;
    }

    private void CreateVictimJoint(Rigidbody2D victimRb, Vector2 hitPoint, float pullDistance)
    {
        victimJoint = victimRb.gameObject.AddComponent<SpringJoint2D>();
        victimJoint.autoConfigureDistance = false;
        victimJoint.enableCollision = true;
        victimJoint.frequency = grappleFrequency;
        victimJoint.dampingRatio = grappleDamping;
        victimJoint.distance = pullDistance;

        victimJoint.anchor = victimRb.transform.InverseTransformPoint(hitPoint);
        victimJoint.connectedBody = null;
        victimJoint.autoConfigureConnectedAnchor = false;
        victimJoint.connectedAnchor = tongueOrigin.position;
    }

    private void StartRetracting()
    {
        if (grappleJoint != null)
        {
            Destroy(grappleJoint);
            grappleJoint = null;
        }

        if (victimJoint != null)
        {
            Destroy(victimJoint);
            victimJoint = null;
        }

        if (grabbedPlayer != null)
        {
            grabbedPlayer.SetTonguePulled(false);
            grabbedPlayer = null;
        }
        
        if (grabbedMosquito != null)
        {
            grabbedMosquito.isTonguePulled = false;
            grabbedMosquito = null;
        }

        if (grabbedFly != null)
        {
            if (grabbedFly.IsChewing)
                grabbedFly.HideAfterRetrieval();
            else if (grabbedFly.TryGetComponent(out FlyManager flyManager))
                flyManager.SetGrabbed(false);

            grabbedFly = null;
        }

        isGrabbingMosquito = false;
        isGrabbingFly = false;
        grabbedLotus = null;
        forcedPullTimer = forcedPullTime;
        attachedTransform = null;
        hasInstantiatedParticles = false;
        tongueState = TongueState.Retracting;
    }

    public void OnFlySwallowed(FlyScript fly)
    {
        if (grabbedFly != fly) return;

        StartRetracting();
    }
    
    private void RetractTongue()
    {
        tongueEndPosition = Vector2.MoveTowards(tongueEndPosition, tongueOrigin.position, retractionSpeed * Time.deltaTime);

        if (Vector2.Distance(tongueEndPosition, tongueOrigin.position) < 0.05f)
        {
            tongueEndPosition = tongueOrigin.position;
            tongueState = TongueState.Idle;
            tongueRenderer.enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (tongueState == TongueState.Attached && attachedTransform != null)
            tongueEndPosition = attachedTransform.TransformPoint(attachedLocalPoint);

        if (tongueState == TongueState.Idle) return;

        tongueRenderer.SetPosition(0, tongueOrigin.position);
        tongueRenderer.SetPosition(1, tongueEndPosition);

        if (victimJoint != null) victimJoint.connectedAnchor = tongueOrigin.position;
    }

    private void CreateGrappleJoint(RaycastHit2D hit)
    {
        if (grappleJoint != null)
            Destroy(grappleJoint);

        grappleJoint = gameObject.AddComponent<SpringJoint2D>();
        grappleJoint.autoConfigureDistance = false;
        grappleJoint.enableCollision = true;
        grappleJoint.distance = grappleDistance;
        grappleJoint.frequency = desiredGrappleFrequency;
        grappleJoint.dampingRatio = grappleDamping;
        grappleJoint.connectedBody = hit.rigidbody;
        grappleJoint.autoConfigureConnectedAnchor = false;
        grappleJoint.anchor = transform.InverseTransformPoint(tongueOrigin.position);
        grappleJoint.connectedAnchor = hit.rigidbody != null ? hit.rigidbody.transform.InverseTransformPoint(hit.point) : hit.point;

        if (hit.collider.CompareTag("Lotus"))
        {
            grabbedLotus = hit.collider.gameObject;
        }
    }

    private IEnumerator CleanupParticles(ParticleSystem particles)
    {
        yield return new WaitForSeconds(particles.main.duration);
        Destroy(particles.gameObject);
    }

    private void OnTonguePressed(InputAction.CallbackContext ctx)
    {
        SetTongueButton(true, aimAction.ReadValue<Vector2>());
    }

    private void OnTongueReleased(InputAction.CallbackContext ctx)
    {
        SetTongueButton(false, Vector2.zero);
    }
}
