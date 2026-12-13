using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    
    [SerializeField] private float gameTime;
    [SerializeField] private TextMeshProUGUI gameTimeText;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private CharacterData[] selectedCharacters = new CharacterData[2];

    public CharacterData[] SelectedCharacters => selectedCharacters;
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
        Time.timeScale = 1;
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
    }

    public void AttemptPause()
    {
        if (!isPaused)
        {
            isPaused = true;
            Time.timeScale = 0;
        }
        else
        {
            isPaused = false;
            Time.timeScale = 1;
        }
    }
}
