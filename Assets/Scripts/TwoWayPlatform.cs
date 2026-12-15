using System.Collections.Generic;
using UnityEngine;

public class TwoWayPlatform : MonoBehaviour
{
    public List<PlayerController> players;
    private float waitTime = 0.5f;
    private EdgeCollider2D col;
    private void Awake()
    {
        col = GetComponent<EdgeCollider2D>();
    }
    
    private void Update()
    {
        if (players.Count == 0)
        {
            col.enabled = true;
            waitTime = 0.5f;
            return;
        }
        foreach (PlayerController player in players)
        {
            if (player.Move.y > -0.01)
            {
                waitTime = 0.5f;
            }

            if (player.Move.y < -0.01)
            {
                if (waitTime <= 0)
                {
                    col.enabled = false;
                    waitTime = 0.5f;
                }
                else
                {
                    waitTime -= Time.deltaTime;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            players.Add(player);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if  (collision.TryGetComponent(out PlayerController player))
        {
            players.Remove(player);
        }
    }
}
