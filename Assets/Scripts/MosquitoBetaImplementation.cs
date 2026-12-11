using UnityEngine;

public class MosquitoBetaImplementation : MonoBehaviour
{
    public bool isTonguePulled;
    public enum EffectType
    {
        Jump,
        Invincibility,
        Poison
    }

    public EffectType effectType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player)/* && isTonguePulled*/)
        {
            player.ApplyBuffs(effectType);
            Destroy(gameObject);
        }
    }
}
