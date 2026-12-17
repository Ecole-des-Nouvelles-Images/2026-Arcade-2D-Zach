using UnityEngine;

public class LotusScript : MonoBehaviour
{
    public bool isUsed = false;
    [SerializeField] private float retractTime;
    private float retractTimer;
    private Vector3 originalScale = new Vector3(2, 2, 1);
    [SerializeField] private Vector3 scaleToSwitchTo = new Vector3(0.5f, 0.5f, 0.5f);
    private bool hasBeenUsed;
    private ParticleSystem particles;

    private void Awake()
    {
        particles = GetComponentInChildren<ParticleSystem>();
    }

    private Animator anim;
    private CircleCollider2D circleCollider;
    
    private void Start()
    {
        anim = GetComponent<Animator>();
        circleCollider = GetComponent<CircleCollider2D>();    
        transform.localScale = originalScale;
        retractTimer = retractTime;
    }
    private void Update()
    {
        if (retractTimer > 0) retractTimer -= Time.deltaTime;

        if (hasBeenUsed && retractTimer > 0)
        {
            anim.SetBool("HasBeenUsed", true);
            circleCollider.enabled = false;
            transform.localScale = scaleToSwitchTo;
        }
        if (hasBeenUsed && retractTimer <= 0)
        {
            circleCollider.enabled = true;
            anim.SetBool("HasBeenUsed", false);
            hasBeenUsed = false;
            retractTimer = retractTime;
            transform.localScale = originalScale;
        }

        if (isUsed ^ hasBeenUsed)
        {
            particles.Play();
        }
    }

    private void LateUpdate()
    {
        hasBeenUsed = isUsed;
    }
}
