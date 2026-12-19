using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] scoreTexts;
    [SerializeField] private float countDuration = 0.5f;
    private Coroutine[] scoreCoroutines = new Coroutine[2];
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

        int oldScore = playerScores[playerIndex];
        playerScores[playerIndex] += amount;

        if (scoreCoroutines[playerIndex] != null)
            StopCoroutine(scoreCoroutines[playerIndex]);

        scoreCoroutines[playerIndex] = StartCoroutine(AnimateScore(playerIndex, oldScore, playerScores[playerIndex]));
    }

    private void UpdateScoreUI()
    {
        for (int i = 0; i < playerScores.Length; i++)
            scoreTexts[i].text = playerScores[i].ToString();
    }
    
    private IEnumerator AnimateScore(int playerIndex, int startScore, int targetScore)
    {
        float elapsedTime = 0f;

        while (elapsedTime < countDuration)
        {
            elapsedTime += Time.deltaTime;

            int displayedScore = Mathf.RoundToInt( Mathf.Lerp(startScore, targetScore, elapsedTime / countDuration));

            scoreTexts[playerIndex].text = displayedScore.ToString();

            yield return null;
        }

        scoreTexts[playerIndex].text = targetScore.ToString();
        scoreCoroutines[playerIndex] = null;
    }
    
    public int GetScore(int playerIndex)
    {
        return playerScores[playerIndex];
    }
}
