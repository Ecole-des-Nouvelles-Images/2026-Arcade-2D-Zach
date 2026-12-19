using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
   
    public enum GameState
    {
        Starting,
        Playing,
        Paused,
        Finished
    }
    
    public GameState gameMangerState { get; private set; }
    
    [SerializeField] private SaveData saveData;
    [SerializeField] private float gameTime;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private int countDownTime;

    private TextMeshProUGUI gameTimeText;
    private TextMeshProUGUI countdownText; 
    private float gameTimer;
    private float currentMosquitoSpawnTimer;
    [SerializeField] private float mosquitoSpawnTimer;
    [SerializeField] private GameObject flyPrefab;
    [SerializeField] private Transform[] flySpawnPoints;
    [SerializeField] private GameObject mosquitoPrefab;
    [SerializeField] private Transform[] mosquitoSpawnPoints;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

    }
    private void Start()
    {
        countdownText = GameObject.Find("CountdownText").GetComponent<TextMeshProUGUI>();
        gameTimeText = GameObject.Find("GameTimeText").GetComponent<TextMeshProUGUI>();
        gameTimer = gameTime;
        StartCoroutine(StartCountdown());
        ChangeState(GameState.Starting);
        Time.timeScale = 0;
    }

    private void ChangeState(GameState newState)
    {
        gameMangerState = newState;
    }
    
    private void Update()
    {
        if (gameMangerState is not GameState.Playing) return;

        if (gameTimer > 0)
        {
            gameTimer -= Time.deltaTime;
            gameTimeText.text = gameTimer.ToString("F0"); 
        }
        else
        {
            EndGame();
        }

        if (currentMosquitoSpawnTimer <= 0)
        {
            SpawnMosquito();
            currentMosquitoSpawnTimer = mosquitoSpawnTimer;
        }

        if (currentMosquitoSpawnTimer > 0)
        {
            currentMosquitoSpawnTimer -= Time.deltaTime;
        }
    }

    public void AttemptPause()
    {
        if (gameMangerState is GameState.Playing)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0;
        }
        else if (gameMangerState is GameState.Paused)
        {
            ChangeState(GameState.Playing);
            Time.timeScale = 1;
        }
    }
    
    private void EndGame()
    {
        ChangeState(GameState.Finished);
        int highestScore = Mathf.Max(ScoreManager.instance.GetScore(0), ScoreManager.instance.GetScore(1));
        saveData.UpdateHighScore(highestScore);
        gameOverText.SetActive(true);
        Time.timeScale = 0;
    }
    
    private IEnumerator StartCountdown()
    {
        for (int i = countDownTime; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }
        countdownText.text = "GO!";
        yield return new WaitForSecondsRealtime(0.75f);
        countdownText.gameObject.SetActive(false);
        Time.timeScale = 1;
        ChangeState(GameState.Playing);
        SpawnFly();
    }

    public void SpawnFly()
    {
        if (flySpawnPoints.Length <= 0) return;
        int randomSpawn = Random.Range(0, flySpawnPoints.Length);
        Instantiate(flyPrefab, flySpawnPoints[randomSpawn].position, Quaternion.identity);
    }

    public void SpawnMosquito()
    {
        if (mosquitoSpawnPoints.Length <= 0) return; 
        int randomSpawn = Random.Range(0, mosquitoSpawnPoints.Length);
        Instantiate(mosquitoPrefab, mosquitoSpawnPoints[randomSpawn].position, Quaternion.identity);
    }
}
