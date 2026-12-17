using UnityEngine;

public class LotusScript : MonoBehaviour
{
    public bool isUsed = false;
    [SerializeField] private float retractTime;
    [SerializeField] private Vector3 scaleToSwitchTo = new Vector3(0.5f, 0.5f, 0.5f);

    private float retractTimer;
    private Vector3 originalScale = new Vector3(2, 2, 1);
    private bool hasBeenUsed;
    private bool isRetracting;
    private ParticleSystem particles;
    private Animator anim;
    private CircleCollider2D circleCollider;

    private void Awake()
    {
        particles = GetComponentInChildren<ParticleSystem>();
        anim = GetComponent<Animator>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    private void Start()
    {
        transform.localScale = originalScale;
    }

    private void Update()
    {
        if (isUsed ^ hasBeenUsed)
        {
            particles.Play();

            if (isUsed)
            {
                isRetracting = true;
                retractTimer = retractTime;
                circleCollider.enabled = false;
                anim.SetBool("HasBeenUsed", true);
                transform.localScale = scaleToSwitchTo;
            }
        }

        if (isRetracting)
        {
            retractTimer -= Time.deltaTime;

            if (retractTimer <= 0)
            {
                isRetracting = false;
                isUsed = false;
                circleCollider.enabled = true;
                anim.SetBool("HasBeenUsed", false);
                transform.localScale = originalScale;
            }
        }

        hasBeenUsed = isUsed;
    }
}