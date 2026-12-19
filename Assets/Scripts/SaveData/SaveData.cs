using System.IO;
using UnityEngine;

public class SaveData : MonoBehaviour
{
    public static SaveData instance;
    
    [SerializeField] private int frogPNGThreshold = 500;
    [SerializeField] private int zebiLaNouilleThreshold = 1500;

    private SaveDataFile data = new SaveDataFile();
    private string savePath;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
        LoadFromJson();
    }

    private void SaveIntoJson()
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    private void LoadFromJson()
    {
        if (!File.Exists(savePath))
        {
            SaveIntoJson();
            return;
        }
        string json = File.ReadAllText(savePath);
        data = JsonUtility.FromJson<SaveDataFile>(json);
    }

    public void UpdateHighScore(int score)
    {
        data.highScore = Mathf.Max(data.highScore, score);

        CheckUnlocks();
        SaveIntoJson();
    }

    private void CheckUnlocks()
    {
        if (data.highScore >= frogPNGThreshold)
            data.frogPNGUnlocked = true;

        if (data.highScore >= zebiLaNouilleThreshold)
            data.zebiLaNouilleUnlocked = true;
    }

    public int GetHighScore() => data.highScore;
    public bool IsFrogPNGUnlocked() => data.frogPNGUnlocked;
    public bool IsZebiLaNouilleUnlocked() => data.zebiLaNouilleUnlocked;
}

[System.Serializable]
public class SaveDataFile
{
    public int highScore;
    public bool frogPNGUnlocked;
    public bool zebiLaNouilleUnlocked;
}