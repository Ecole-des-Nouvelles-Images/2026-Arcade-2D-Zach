using System.Collections.Generic;
using UnityEngine;

public class FlyScript : MonoBehaviour
{
    [Header("Chewing")]
    [SerializeField] private float chewingDuration = 5f;
    [SerializeField] private float scoreInterval = 1f;
    [SerializeField] private int pointsPerInterval = 10;
    [SerializeField] private int swallowingBonus = 50;
    private SpriteRenderer spriteRenderer;
    private Collider2D flyCollider;
    private FlyManager flyManager;

    private static readonly List<FlyScript> activeFlies = new List<FlyScript>();

    private PlayerController chewingPlayer;
    private float chewingTimer;
    private float nextScoreTime;
    private bool isChewing;

    public bool IsChewing => isChewing;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        flyCollider = GetComponent<Collider2D>();
        flyManager = FindAnyObjectByType<FlyManager>();
    }
    
    private void OnEnable()
    {
        activeFlies.Add(this);
    }

    private void OnDisable()
    {
        activeFlies.Remove(this);
    }

    private void Update()
    {
        if (!isChewing) return;

        chewingTimer += Time.deltaTime;

        while (chewingTimer >= nextScoreTime && nextScoreTime <= chewingDuration)
        {
            ScoreManager.instance.AddScore(chewingPlayer.PlayerIndex, pointsPerInterval);
            nextScoreTime += Mathf.Max(0.01f, scoreInterval);
        }

        if (chewingTimer >= chewingDuration)
            FinishChewing();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isChewing) return;
        if (!other.TryGetComponent(out PlayerController player)) return;

        StartChewing(player);
    }

    private void StartChewing(PlayerController player)
    {
        isChewing = true;
        chewingPlayer = player;
        chewingTimer = 0f;
        nextScoreTime = Mathf.Max(0.01f, scoreInterval);
        player.SetChewingFly(true);
        flyManager?.SetChewing();
        spriteRenderer.enabled = false;
        flyCollider.enabled = false;
        player.GetComponent<TongueController>()?.OnFlySwallowed(this);
    }

    public static FlyScript TrySteal(PlayerController victim, PlayerController thief)
    {
        for (int i = activeFlies.Count - 1; i >= 0; i--)
        {
            FlyScript fly = activeFlies[i];

            if (fly == null || !fly.isChewing || fly.chewingPlayer != victim)
                continue;

            victim.SetChewingFly(false);
            thief.SetChewingFly(true);
            fly.chewingPlayer = thief;

            return fly;
        }
        return null;
    }

    public void ShowOnTongue(Vector2 position)
    {
        transform.position = position;
        spriteRenderer.enabled = true;
        flyManager?.SetGrabbed(true);
    }

    public void HideAfterRetrieval()
    {
        spriteRenderer.enabled = false;
        flyManager?.SetChewing();
    }
    
    private void FinishChewing()
    {
        chewingPlayer.SetChewingFly(false);
        ScoreManager.instance.AddScore(chewingPlayer.PlayerIndex, swallowingBonus);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Application.isPlaying)
            GameManager.instance.SpawnFly();
    }
}