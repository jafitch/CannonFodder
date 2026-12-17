using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using UnityEngine;
using System.Net.Http;

public class SignalRManager : MonoBehaviour
{
    public static SignalRManager Instance;
    private HubConnection hubConnection;

    // Update this port to match your local ASP.NET development server
    private string hubUrl = "https://localhost:7175/cannonfodderhub";

    // Queue to safely run UI updates on Unity's main thread
    private readonly Queue<Action> mainThreadActions = new Queue<Action>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Update()
    {
        // Execute any pending UI actions on the main thread
        while (mainThreadActions.Count > 0)
        {
            mainThreadActions.Dequeue()?.Invoke();
        }
    }

    // Helper to safely trigger the GameManager dialog from background threads
    private void ShowSafeDialog(string message, float duration = 2f)
    {
        mainThreadActions.Enqueue(() =>
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ShowDialog(message, duration);
            }
            else Debug.Log(message); // Fallback if GameManager hasn't loaded yet
        });
    }

    async void Start()
    {
        // 1. Prove the script is actually awake
        Debug.Log("--> SignalRManager Start() is running!");
        if (GameSettings.Instance != null && !string.IsNullOrEmpty(GameSettings.Instance.activeGameId))
        {
            return;
        }

        if (GameSettings.Instance == null)
        {
            Debug.LogError("--> GameSettings.Instance is missing! The router is broken.");
            return;
        }
        Debug.Log($"--> I found GameSettings attached to the GameObject named: {GameSettings.Instance.gameObject.name}");
        // 2. Print exactly what the router sees
        Debug.Log($"--> Router Check: Mode is {GameSettings.Instance.currentMode}, Loading is {GameSettings.Instance.isLoadingSave}");

        if (GameSettings.Instance.currentMode == GameMode.VsMaui && !GameSettings.Instance.isLoadingSave)
        {
            Debug.Log("--> Router condition met! Attempting to connect to hub...");
            await ConnectToHub();
        }
        else
        {
            Debug.LogWarning("--> Router condition FAILED. SignalR will not connect.");
        }
    }

    private async Task ConnectToHub()
    {
        hubConnection = new HubConnectionBuilder()
    .WithUrl(hubUrl, options =>
    {
        // This tells Unity to ignore the local HTTPS certificate error!
        options.HttpMessageHandlerFactory = (handler) =>
        {
            if (handler is HttpClientHandler clientHandler)
            {
                clientHandler.ServerCertificateCustomValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) => { return true; };
            }
            return handler;
        };
    })
    .Build();

        hubConnection.On("PlayerJoined", () =>
        {
            ShowSafeDialog("Opponent connected! Game is ready.", 3f);
            // Unlock the board for the Setup Phase here
        });

        hubConnection.On<int, int>("ReceiveAttack", (rowCoord, colCoord) =>
        {
            // Push EVERYTHING to Unity's main thread queue so it is allowed to spawn hit markers
            mainThreadActions.Enqueue(() =>
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ShowDialog($"Opponent fired at Row: {rowCoord}, Col: {colCoord}", 2f);
                    GameManager.Instance.ProcessEnemyAttack(rowCoord, colCoord);
                }
            });
        });

        hubConnection.On<int, int, bool>("AttackResult", (x, y, isHit) =>
        {
            mainThreadActions.Enqueue(() =>
            {
                if (GameManager.Instance != null)
                {
                    Debug.Log($"--> SERVER SENT: isHit = {isHit} for Row {x}, Col {y}");
                    GameManager.Instance.ShowDialog(isHit ? "DIRECT HIT!" : "MISS!", 2f);

                    // Trigger the new GameManager method to spawn the correct peg
                    GameManager.Instance.SpawnNetworkHitMarker(x, y, isHit);
                }
            });
        });

        try
        {
            await hubConnection.StartAsync();
            ShowSafeDialog("SignalR Connected to ASP.NET API!", 2f);
            await hubConnection.InvokeAsync("JoinGame", GameSettings.Instance.activeGameId);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"--> SignalR Connection Error: {ex.Message}");
            ShowSafeDialog($"SignalR Connection Error: {ex.Message}", 4f);
        }
    
    }

    public async void SendAttack(int rowCoord, int colCoord)
    {
        if (hubConnection != null && hubConnection.State == HubConnectionState.Connected)
        {
            await hubConnection.InvokeAsync("FireAttack", GameSettings.Instance.activeGameId, rowCoord, colCoord);
        }
    }
}