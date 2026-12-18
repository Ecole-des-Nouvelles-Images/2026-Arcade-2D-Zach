using UnityEngine;

public class FlyScript : MonoBehaviour 
{
    [SerializeField] private int scoreValue = 50;
    public bool isTonguePulled;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (/*isTonguePulled && */other.TryGetComponent(out PlayerController player))
        {
            ScoreManager.instance.AddScore(player.PlayerIndex, scoreValue);
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        GameManager.instance.SpawnFly();
    }
}