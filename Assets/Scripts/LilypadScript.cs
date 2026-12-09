using System.Collections;
using UnityEngine;

public class LilypadScript : MonoBehaviour
{
    [SerializeField] private float timeToBreak = 1.5f;
    [SerializeField] private float timeToRegenerate = 3f;

    private float breakTimer;
    private int playersOnPad;
    private bool isBroken;

    private SpriteRenderer sr;
    private BoxCollider2D bc;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        breakTimer = timeToBreak;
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
    }

    private IEnumerator BreakAndRegenerate()
    {
        isBroken = true;
        playersOnPad = 0; 
        sr.color = Color.gray3;
        bc.enabled = false;

        yield return new WaitForSeconds(timeToRegenerate);

        breakTimer = timeToBreak;
        sr.color = Color.white;
        bc.enabled = true;
        isBroken = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playersOnPad++;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playersOnPad = Mathf.Max(0, playersOnPad - 1);
    }
}