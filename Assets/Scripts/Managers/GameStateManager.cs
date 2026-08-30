using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public GameState State { get; set; }

    private const string SaveKey = "GameState";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadState();
    }

    public void SaveState()
    {
        string json = JsonUtility.ToJson(State);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public void LoadState()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            State = JsonUtility.FromJson<GameState>(json);
        }
        else
        {
            State = new GameState();
        }
    }

    public void ResetState()
    {
        State = new GameState();

        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
