using System.Data.Common;
using System.IO;
using UnityEngine;

public class GameState : MonoBehaviour
{

    public static GameState Instance;

    public string TopPlayerName;
    public string playerName;
    public int TopPlayerScore;
    public int playerScore;

    private void Awake()
    {
        //Prevent duplicates
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTopScore();
    }
    
    [System.Serializable]
    class SaveData
    {
        public string TopPlayerName;
        public int TopPlayerScore;
    }
    public void SaveName(string input)
    {
        playerName = input;
    }
    public void SaveScore()
    {
        SaveData data = new SaveData();
        data.TopPlayerName = playerName;
        data.TopPlayerScore = playerScore;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadTopScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            TopPlayerName = data.TopPlayerName;
            TopPlayerScore = data.TopPlayerScore;
        }
    }

}
