using UnityEditor;
using UnityEngine;

public class TwoWayPlatform : MonoBehaviour
{
    [SerializeField] private float dropDelay = 0.5f;

    private EdgeCollider2D col;
    private PlayerController[] players = new PlayerController[2];
    private float[] waitTimers = new float[2];
    private bool[] isDropping = new bool[2];

    private void Awake()
    {
        col = GetComponent<EdgeCollider2D>();
    }

    private void Update()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] == null) continue;

            if (players[i].Move.y >= -0.01f)
            {
                waitTimers[i] = dropDelay;
                continue;
            }

            if (isDropping[i]) continue;

            waitTimers[i] -= Time.deltaTime;

            if (waitTimers[i] <= 0f)
            {
                Physics2D.IgnoreCollision(col, players[i].GetComponent<Collider2D>(), true);
                isDropping[i] = true;
            }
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
            if (players[i] == null)
            {
                players[i] = player;
                waitTimers[i] = dropDelay;
                return;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.TryGetComponent(out PlayerController player)) return;

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != player) continue;

            Physics2D.IgnoreCollision(col, player.GetComponent<Collider2D>(), false);

            players[i] = null;
            waitTimers[i] = 0f;
            isDropping[i] = false;
            return;
        }
    }
}
