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
    
    [SerializeField] private float gameTime;
    [SerializeField] private GameObject gameOverText;

    private TextMeshProUGUI gameTimeText;
    private TextMeshProUGUI countdownText; 
    private bool isPaused = false;
    private float gameTimer;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        countdownText = GameObject.Find("CountdownText").GetComponent<TextMeshProUGUI>();
        gameTimeText = GameObject.Find("GameTimeText").GetComponent<TextMeshProUGUI>();
        gameTimer = gameTime;
        StartCoroutine(StartCountdown());
        gameMangerState = GameState.Starting;
        Time.timeScale = 0;
    }

    private void ChangeState(GameState newState)
    {
        gameMangerState = newState;
    }
    
    private void Update()
    {
        if (gameMangerState != GameState.Playing) return;

        if (gameTimer > 0)
        {
            gameTimer -= Time.deltaTime;
            gameTimeText.text = gameTimer.ToString("F0"); 
        }
        else
        {
            EndGame();
        }
    }

    public void AttemptPause()
    {
        if (gameMangerState == GameState.Playing)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0;
        }
        else if (gameMangerState == GameState.Paused)
        {
            ChangeState(GameState.Playing);
            Time.timeScale = 1;
        }
    }
    
    private void EndGame()
    {
        ChangeState(GameState.Finished);
        gameOverText.SetActive(true);
        Time.timeScale = 0;
    }
    
    private IEnumerator StartCountdown()
    {
        if (countdownText == null)
        {
            Debug.LogError("CountdownText is null");
            yield break;
        }
        countdownText.gameObject.SetActive(true);

        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }
        countdownText.text = "GO!";
        yield return new WaitForSecondsRealtime(0.75f);

        countdownText.gameObject.SetActive(false);
        Time.timeScale = 1;
        gameMangerState = GameState.Playing;
    }
}
