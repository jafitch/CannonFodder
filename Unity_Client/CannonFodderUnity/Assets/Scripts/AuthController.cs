using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AuthController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text statusText;
    public GameObject authPanel;
    public GameObject mainMenuPanel;

    [Header("API Settings")]
    private string baseApiUrl = "https://localhost:7175/api/User";

    private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    public class AuthResponseDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
    }
    public class ErrorResponseDto
    {
        public string Message { get; set; }
    }
    void Start()
    {
        bool isLoggedIn = GameSettings.Instance != null &&
                          !string.IsNullOrEmpty(GameSettings.Instance.localPlayerId);

        authPanel.SetActive(!isLoggedIn);
        mainMenuPanel.SetActive(isLoggedIn);

        statusText.text = isLoggedIn
            ? $"Hello, {GameSettings.Instance.localPlayerUsername}"
            : "";
    }

    public async void OnLoginClicked()
    {
        await Authenticate("authenticate");
        
    }

    public async void OnRegisterClicked()
    {
        await Authenticate("register");
    }

    private async Task Authenticate(string endpoint)
    {
        statusText.text = "";
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            statusText.text = "Enter both a username and password.";
            return;
        }

        try
        {
            var payload = new { username, password };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"{baseApiUrl}/{endpoint}", content);

            if (!response.IsSuccessStatusCode)
            {
                string errorJson = await response.Content.ReadAsStringAsync();
                try
                {
                    var err = JsonSerializer.Deserialize<ErrorResponseDto>(
                        errorJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );
                    statusText.text = !string.IsNullOrEmpty(err?.Message) ? err.Message : errorJson.Trim('"');
                }
                catch
                {
                    statusText.text = errorJson.Trim('"');
                }
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var user = JsonSerializer.Deserialize<AuthResponseDto>(json, options);

           
            GameSettings.Instance.localPlayerId = user.Id;
            GameSettings.Instance.localPlayerUsername = user.Username;


            Debug.Log($"Logged in as {user.Username} ({user.Id})");
            statusText.text = $"Hello, {user.Username}";
            authPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
            
        }
        catch (Exception ex)
        {
            statusText.text = "Could not connect to server.";
            Debug.LogError($"Auth error: {ex.Message} | Inner: {ex.InnerException?.Message}");
        }
    }
}