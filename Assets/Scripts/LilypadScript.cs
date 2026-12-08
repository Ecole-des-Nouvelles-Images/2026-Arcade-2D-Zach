using UnityEngine;

public class LilypadScript : MonoBehaviour
{
    [SerializeField] private float timeToBreak;
    [SerializeField] private float timeToRegenerate;

    private float timerToBreak;
    private float timerToRegenerate;
    private bool isBroken;

    private SpriteRenderer sr;
    private BoxCollider2D bc;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
    }
    
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            timerToBreak -= Time.deltaTime;
            Debug.Log(timerToBreak);
        }
    }

    private void Update()
    {
        if (isBroken)
        {
            sr.color = Color.gray3;
            bc.enabled = false;
            timerToRegenerate -= Time.deltaTime;
            timerToBreak = timeToBreak;
        }

        if (timerToRegenerate <= 0)
        {
            isBroken = false;
            sr.color = Color.white;
            bc.enabled = true;
            timerToRegenerate = timeToRegenerate;
        }

        if (timerToBreak <= 0)
        {
            isBroken = true;
        }
    }
}
