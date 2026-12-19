using UnityEngine;

public class MosquitoScript : MonoBehaviour
{
    public bool isTonguePulled;
    private SpriteRenderer sr;
    [SerializeField] private ParticleSystem[] effectParticles = new ParticleSystem[4];
    public bool isRandom = true;
    private bool hasBeenTaken;
    
    public enum EffectType
    {
        Jump,
        Invincibility,
        Poison,
        Sticky,
    }

    public EffectType effectType;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (isRandom)
        {
            int randomEffect = Random.Range(0, 4);
            effectType = (EffectType)randomEffect;
        }

        switch(effectType)
        {
            case EffectType.Jump:
                sr.color = Color.lightGreen;
                effectParticles[0].Play();
                break;
            case EffectType.Invincibility:
                sr.color = Color.yellow;
                effectParticles[1].Play();
                break;
            case EffectType.Poison:
                sr.color = Color.mediumPurple;
                effectParticles[2].Play();
                break;
            case EffectType.Sticky:
                sr.color = Color.darkGreen;
                effectParticles[3].Play();
                break;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController player) /* && isTonguePulled */)
        {
            if (hasBeenTaken) return;
            hasBeenTaken = true;

            player.ApplyBuffs(effectType);
            Destroy(gameObject);
        }
    }
}
