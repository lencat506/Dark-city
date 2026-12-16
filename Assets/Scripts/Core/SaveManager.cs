
using UnityEngine;
using System;

[Serializable]
public class PlayerSaveData
{
    public int currentChapter = 1;
    public int completedMissions = 0;
    public int money = 0;

    public float positionX;
    public float positionY;
    public float positionZ;

    public float musicVolume = 0.8f;
    public float soundVolume = 0.8f;
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    public PlayerSaveData Data { get; private set; }

    private const string SaveKey = "DARK_CITY_SAVE";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadGame();
    }

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(Data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("DARK CITY: Save completed.");
    }

    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            Data = new PlayerSaveData();
            SaveGame();
            return;
        }

        string json = PlayerPrefs.GetString(SaveKey);

        Data = JsonUtility.FromJson<PlayerSaveData>(json);

        if (Data == null)
            Data = new PlayerSaveData();
    }

    public void SavePlayerPosition(Transform player)
    {
        if (player == null)
            return;

        Data.positionX = player.position.x;
        Data.positionY = player.position.y;
        Data.positionZ = player.position.z;

        SaveGame();
    }

    public void RestorePlayerPosition(Transform player)
    {
        if (player == null || Data == null)
            return;

        player.position = new Vector3(
            Data.positionX,
            Data.positionY,
            Data.positionZ
        );
    }

    public void CompleteMission()
    {
        Data.completedMissions++;
        SaveGame();
    }

    public void SetChapter(int chapter)
    {
        Data.currentChapter = Mathf.Max(1, chapter);
        SaveGame();
    }

    public void AddMoney(int amount)
    {
        Data.money = Mathf.Max(0, Data.money + amount);
        SaveGame();
    }

    public void ResetSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        Data = new PlayerSaveData();
        SaveGame();
    }
}
