using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private string baseApiUrl = "https://localhost:7175/api/game";
    private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private class CreateGameResponseDto
    {
        public string Id { get; set; }
    }
    // Button 1: Network / MAUI Matchmaking
    public void StartNetworkGame()
    {
        GameSettings.Instance.currentMode = GameMode.VsMaui;
        GameSettings.Instance.isLoadingSave = false;
        SceneManager.LoadScene("GameSelection");
    }

    // Button 2: Dummy AI (Which will eventually be Gemini)
    public async void StartAIGame()
    {
        if (GameSettings.Instance == null || string.IsNullOrEmpty(GameSettings.Instance.localPlayerId))
        {
            Debug.LogError("Cannot start AI game: localPlayerId is missing.");
            return;
        }

        try
        {
            var payload = new { user1Id = GameSettings.Instance.localPlayerId };
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await httpClient.PostAsync($"{baseApiUrl}/create-computer", content);
            if (!response.IsSuccessStatusCode)
            {
                string errBody = await response.Content.ReadAsStringAsync();
                Debug.LogError($"Failed to create computer game: {(int)response.StatusCode} {response.ReasonPhrase} | Body: {errBody}");
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var game = JsonSerializer.Deserialize<CreateGameResponseDto>(json, options);

            GameSettings.Instance.activeGameId = game.Id;
            GameSettings.Instance.currentMode = GameMode.VsGemini;

            SceneManager.LoadScene("BattleBoard");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error starting AI game: {ex.Message}");
        }
    }

    // Button 3: Quit
    public void OnQuitClicked()
    {
        Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void LoadBattleBoard()
    {
        SceneManager.LoadScene("BattleBoard");
    }
}