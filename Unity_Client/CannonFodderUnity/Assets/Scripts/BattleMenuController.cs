using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BattleMenuController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject menuOverlayPanel;
    public TMP_Text forfeitButtonText; // Drag BtnForfeitGame's child Text (TMP) here

    private bool confirmingForfeit = false;
    
    [Header("API Settings")]
    private string baseApiUrl = "https://localhost:7175/api/game";
    private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    void Start()
    {
        if (menuOverlayPanel != null)
            menuOverlayPanel.SetActive(false);
    }

    void Update()
    {
        // Optional: allow Esc key to toggle the menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }
    private void ResetForfeitConfirmation()
    {
        confirmingForfeit = false;
        if (forfeitButtonText != null)
            forfeitButtonText.text = "Forfeit Game";
    }
    public void ToggleMenu()
    {
        if (menuOverlayPanel != null)
        {
            menuOverlayPanel.SetActive(!menuOverlayPanel.activeSelf);
            ResetForfeitConfirmation();
        }
    }

    public void OnResumeClicked()
    {
        if (menuOverlayPanel != null)
            menuOverlayPanel.SetActive(false);
        ResetForfeitConfirmation();
    }

    public void OnLeaveGameClicked()
    {
        // Leave without ending the match so the player can rejoin later
        GameSettings.Instance.activeGameId = null;
        SceneManager.LoadScene("GameSelection");
    }

    public async void OnForfeitGameClicked()
    {
        if (!confirmingForfeit)
        {
            confirmingForfeit = true;
            if (forfeitButtonText != null)
                forfeitButtonText.text = "Confirm Forfeit?";
            return;
        }
        ResetForfeitConfirmation();
        try
        {
            var payload = new
            {
                gameId = GameSettings.Instance.activeGameId,
                userId = GameSettings.Instance.localPlayerId
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await httpClient.PutAsync($"{baseApiUrl}/forfeit", content);

            if (response.IsSuccessStatusCode)
            {
                GameSettings.Instance.activeGameId = null;
                SceneManager.LoadScene("GameSelection");
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                Debug.LogError($"Failed to forfeit game: {err}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error forfeiting game: {ex.Message}");
        }
    }
}