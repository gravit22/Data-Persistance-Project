using System.IO;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score Instance;

    public string currentPlayerName;
    
    public string bestPlayerName;
    public int bestPlayerScore = 0;

    private string savePath;

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        savePath = Application.persistentDataPath + "/score.txt";
    }

    public void UpdateBestPlayer(int currentPlayerScore)
    {
        if (currentPlayerScore <= bestPlayerScore)
        {
            return;
        }
        
        bestPlayerScore = currentPlayerScore;
        bestPlayerName = currentPlayerName;

        Save();
    }

    [System.Serializable]
    public class SaveData
    {
        public string bestPlayerName;
        public int bestPlayerScore;
    }

    public void Save()
    {
        var data = new SaveData
        {
            bestPlayerName = bestPlayerName,
            bestPlayerScore = bestPlayerScore
        };
        
        var json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    public void Load()
    {
        if (File.Exists(savePath))
        {
            var json = File.ReadAllText(savePath);
            var data = JsonUtility.FromJson<SaveData>(json);
            
            bestPlayerName = data.bestPlayerName;
            bestPlayerScore = data.bestPlayerScore;
        }
    }
}
