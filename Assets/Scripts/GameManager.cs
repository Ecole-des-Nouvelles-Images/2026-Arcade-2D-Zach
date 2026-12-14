using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [SerializeField] private float gameTime;
    [SerializeField] private TextMeshProUGUI gameTimeText;
    private float gameTimer;

    private void Awake()
    {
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
        }
    }
}
