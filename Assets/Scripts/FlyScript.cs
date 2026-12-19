using System.Collections.Generic;
using UnityEngine;

public class FlyScript : MonoBehaviour
{
    [Header("Chewing")]
    [SerializeField] private float chewingDuration = 5f;
    [SerializeField] private float scoreInterval = 1f;
    [SerializeField] private int pointsPerInterval = 10;
    [SerializeField] private int swallowingBonus = 50;

    private static readonly List<FlyScript> activeFlies = new List<FlyScript>();

    private PlayerController chewingPlayer;
    private float chewingTimer;
    private float nextScoreTime;
    private bool isChewing;

    public bool IsChewing => isChewing;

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

        if (TryGetComponent(out FlyManager flyManager))
            flyManager.SetChewing();

        if (TryGetComponent(out SpriteRenderer spriteRenderer))
            spriteRenderer.enabled = false;

        if (TryGetComponent(out Collider2D flyCollider))
            flyCollider.enabled = false;

        player.GetComponent<TongueController>()?.OnFlySwallowed(this);
    }

    public static void TrySteal(PlayerController victim, PlayerController thief)
    {
        for (int i = activeFlies.Count - 1; i >= 0; i--)
        {
            FlyScript fly = activeFlies[i];

            if (fly == null || !fly.isChewing || fly.chewingPlayer != victim)
                continue;

            fly.chewingPlayer = thief;
            Debug.Log("fly stolen");
            return;
        }
    }

    private void FinishChewing()
    {
        ScoreManager.instance.AddScore(chewingPlayer.PlayerIndex, swallowingBonus);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (Application.isPlaying)
            GameManager.instance.SpawnFly();
    }
}