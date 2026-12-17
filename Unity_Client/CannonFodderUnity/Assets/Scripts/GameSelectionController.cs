using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSelectionController : MonoBehaviour
{
    [Header("UI References")]
    public Transform gamesListContainer; // Drag your ScrollView's Content object here
    public GameObject gameButtonPrefab;  // Drag your Game Row Prefab here

    [Header("API Settings")]
    private string baseApiUrl = "https://localhost:7175/api/game";
    private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    public class GameSummaryDto
    {
        public string Id { get; set; }
        public string GameState { get; set; }
        public string HostUsername { get; set; }
    }

    async void Start()
    {
        await RefreshOpenGames();
    }

    public async void OnRefreshClicked()
    {
        await RefreshOpenGames();
    }

    public async Task RefreshOpenGames()
    {
        // 1. Clear old buttons from the list
        foreach (Transform child in gamesListContainer)
        {
            Destroy(child.gameObject);
        }

        try
        {
            // 2. Fetch joinable games + this player's InProgress games
            string url = $"{baseApiUrl}/joinable?userId={GameSettings.Instance.localPlayerId}";
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var openGames = JsonSerializer.Deserialize<List<GameSummaryDto>>(json, options);

            // 3. Spawn a button for each game
            foreach (var game in openGames)
            {
                GameObject btnObj = Instantiate(gameButtonPrefab, gamesListContainer);

                TMP_Text btnText = btnObj.GetComponentInChildren<TMP_Text>();
                if (btnText != null)
                {
                    btnText.text = game.GameState == "In Progress"
                        ? $"Resume {game.HostUsername}'s Game"
                        : $"Join {game.HostUsername}'s Game";
                }

                string capturedId = game.Id;
                btnObj.GetComponent<Button>().onClick.AddListener(() => JoinExistingGame(capturedId));
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load open games: {ex.Message} | Inner: {ex.InnerException?.Message}");
        }
    }

    public async void OnCreateNewGameClicked()
    {
        try
        {
            var payload = new { user1Id = GameSettings.Instance.localPlayerId };
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PostAsync($"{baseApiUrl}/create", content);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var newGame = JsonSerializer.Deserialize<GameSummaryDto>(json, options);

            GameSettings.Instance.activeGameId = newGame.Id;
            GameSettings.Instance.currentMode = GameMode.VsMaui;
            SceneManager.LoadScene("BattleBoard");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to create game: {ex.Message}");
        }
    }

    public async void JoinExistingGame(string gameId)
    {
        try
        {
            var payload = new
            {
                gameId = gameId,
                user2Id = GameSettings.Instance.localPlayerId
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await httpClient.PutAsync($"{baseApiUrl}/join", content);

            if (response.IsSuccessStatusCode)
            {
                GameSettings.Instance.activeGameId = gameId;
                GameSettings.Instance.currentMode = GameMode.VsMaui;
                SceneManager.LoadScene("BattleBoard");
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                Debug.LogError($"Failed to join game: {err}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error joining game: {ex.Message}");
        }
    }

    public void OnBackToMenuClicked()
    {
        SceneManager.LoadScene("MainMenu");
    }
   
}