using UnityEngine;

public class TwoWayPlatform : MonoBehaviour
{
    [SerializeField] private float dropDelay = 0.5f;
    [SerializeField] private float surfaceTolerance = 0.05f;

    private EdgeCollider2D col;
    private PlayerController[] players = new PlayerController[2];
    private Collider2D[] playerColliders = new Collider2D[2];
    private float[] waitTimers = new float[2];
    private bool[] isDropping = new bool[2];
    private bool[] isIgnored = new bool[2];

    private float platformY;

    private void Awake()
    {
        col = GetComponent<EdgeCollider2D>();
        platformY = col.transform.TransformPoint(col.points[0]).y;
    }

    private void Update()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] == null) continue;

            if (players[i].Move.y >= -0.01f)
            {
                waitTimers[i] = dropDelay;
                isDropping[i] = false;
            }
            else if (!isDropping[i])
            {
                waitTimers[i] -= Time.deltaTime;

                if (waitTimers[i] <= 0f)
                    isDropping[i] = true;
            }

            bool belowPlatform = playerColliders[i].bounds.min.y < platformY - surfaceTolerance;
            bool shouldIgnore = belowPlatform || isDropping[i];

            if (shouldIgnore == isIgnored[i]) continue;

            Physics2D.IgnoreCollision(col, playerColliders[i], shouldIgnore);
            isIgnored[i] = shouldIgnore;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out PlayerController player)) return;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Vector3.Angle(collision.contacts[i].normal, Vector2.right) <= 180f)
            {
                Physics2D.IgnoreCollision(col, player.GetComponent<Collider2D>(), true);
                return;
            }
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out PlayerController player)) return;
        Physics2D.IgnoreCollision(col, player.GetComponent<Collider2D>(), false);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent(out PlayerController player)) return;

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null) continue;

            players[i] = player;
            playerColliders[i] = collision;
            waitTimers[i] = dropDelay;
            return;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (playerColliders[i] != collision) continue;

            Physics2D.IgnoreCollision(col, playerColliders[i], false);

            players[i] = null;
            playerColliders[i] = null;
            waitTimers[i] = 0f;
            isDropping[i] = false;
            isIgnored[i] = false;
            return;
        }
    }
}