using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class LilypadScript : MonoBehaviour
{
    [SerializeField] private float timeToBreak = 1.5f;
    [SerializeField] private float timeToRegenerate = 3f;
    [SerializeField] private float startX;
    [SerializeField] private float endX;
    [SerializeField] private float moveSpeed;
    [SerializeField] private LayerMask lilypadLayer;
    [SerializeField] private LayerMask deactivatedLayer;

    private bool isMoving = true;

    private float breakTimer;
    private int playersOnPad;
    private bool isBroken;

    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private EdgeCollider2D ec;
    private Rigidbody2D rb;
    
    private float nextX;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        ec = GetComponent<EdgeCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        breakTimer = timeToBreak;
    }

    private void Start()
    {
        transform.position = new Vector2(startX, transform.position.y);
        nextX = endX;
    }
    
    private void Update()
    {
        if (isBroken) return;

        if (playersOnPad > 0)
        {
            breakTimer -= Time.deltaTime;

            if (breakTimer <= 0f)
            {
                StartCoroutine(BreakAndRegenerate());
            }
        }
        else
        {
            breakTimer = timeToBreak;
        }

        if (isMoving)
        {
            if (nextX == endX) rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
            else if (nextX == startX) rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
        }
        else rb.linearVelocity = Vector2.zero;
        UpdateNextX();
    }

    private void UpdateNextX()
    {
        if (transform.position.x > endX)
        {
            nextX = startX;
        }
        else if (transform.position.x < startX)
        {
            nextX = endX;
        }
    }
    
    private IEnumerator BreakAndRegenerate()
    {
        isBroken = true;
        playersOnPad = 0; 
        sr.color = Color.gray3;
        bc.enabled = false;
        ec.enabled = false;

        yield return new WaitForSeconds(timeToRegenerate);

        breakTimer = timeToBreak;
        sr.color = Color.white;
        bc.enabled = true;
        ec.enabled = true;
        isBroken = false;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playersOnPad++;
            isMoving = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playersOnPad = Mathf.Max(0, playersOnPad - 1);
    }
}