using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [SerializeField] private float gameTime;
    [SerializeField] private TextMeshProUGUI gameTimeText;
    [SerializeField] private GameObject gameOverText;
    private bool isPaused = false;
    private float gameTimer;

    private void Awake()
    {
        Time.timeScale = 1;
        gameOverText.SetActive(false);
        if (instance == null) instance = this;
    }
    private void Start()
    {
        gameTimer = gameTime;
    }
    
    private void Update()
    {
        if (gameTimer > 0)
        {
            gameTimer -= Time.deltaTime;
            gameTimeText.text = gameTimer.ToString("F0");
        }
        else
        {
            gameOverText.SetActive(true);
            Time.timeScale = 0;
        }
        
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AttemptPause()
    {
        if (!isPaused)
        {
            isPaused = true;
            Time.timeScale = 0;
        }
        
        if (isPaused)
        {
            isPaused = false;
            Time.timeScale = 1;
        }
    }
}
