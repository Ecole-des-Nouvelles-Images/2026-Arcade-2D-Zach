using UnityEngine;

public class SaveData : MonoBehaviour
{
    [SerializeField] private HighScore highScore = new HighScore();

    public void SaveIntoJson()
    {
        string json = JsonUtility.ToJson(highScore);
        System.IO.File.WriteAllText(Application.persistentDataPath + "/highscore.json", json);
    }
}

[System.Serializable]
public class HighScore
{
    public int score = 99999;
}

[System.Serializable]
public class hasUnlockedFrogPNG
{
    public string achievementName;
    public bool isUnlocked;
}

[System.Serializable]
public class hasUnlockedZebiLaNouille
{
    public string achievementName;
    public bool isUnlocked;
}