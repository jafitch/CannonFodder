using UnityEngine;

public enum GameMode { LocalPassAndPlay, VsGemini, VsMaui }

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;
    public GameMode currentMode = GameMode.LocalPassAndPlay; // Default
    public string activeGameId = "";
    public bool isLoadingSave = false;
    public string localPlayerId;
    public string localPlayerUsername;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // <--- This is the magic line!
        }
        else
        {
            Destroy(gameObject);
        }
    }
}