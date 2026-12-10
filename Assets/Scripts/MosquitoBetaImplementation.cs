using UnityEngine;

public class MosquitoBetaImplementation : MonoBehaviour
{
    public bool isJumpBuffMosquito;
    public bool isInvincibilityMosquito;
    public bool isPoisonMosquito;


    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            if (isInvincibilityMosquito)
            {
                player.ApplyBuffs("invincibility");
                Debug.Log("Invincibility");
                Destroy(gameObject);
            }

            if (isPoisonMosquito)
            {
                player.ApplyBuffs("poison");
                Debug.Log("Poison");
                Destroy(gameObject);
            }

            if (isJumpBuffMosquito)
            {
                player.ApplyBuffs("jumpboost");
                Debug.Log("JumpBoost");
                Destroy(gameObject);
            }
        }
    }
}
