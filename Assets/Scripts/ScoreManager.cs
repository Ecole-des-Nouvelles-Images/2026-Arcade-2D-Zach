using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] scoreTexts;
    private int[] playerScores = new int[2];
    
    public static ScoreManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        UpdateScoreUI();
    }

    public void AddScore(int playerIndex, int amount)
    {
        if (playerIndex < 0 || playerIndex >= playerScores.Length) return;

        playerScores[playerIndex] += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        for (int i = 0; i < playerScores.Length; i++)
            scoreTexts[i].text = playerScores[i].ToString();
    }
}
