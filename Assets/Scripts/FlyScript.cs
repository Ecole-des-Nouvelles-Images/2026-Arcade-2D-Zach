using UnityEngine;

public class FlyScript : MonoBehaviour 
{
    [SerializeField] private int scoreValue = 50;
    public bool isTonguePulled;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player)/* && isTonguePulled*/)
        {
            ScoreManager.instance.AddScore(player.PlayerIndex, scoreValue);
            Destroy(gameObject);
        }
    }
}