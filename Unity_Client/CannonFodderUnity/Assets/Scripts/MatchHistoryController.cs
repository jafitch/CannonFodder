using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class MatchHistoryController : MonoBehaviour
{
    [Header("Summary Stats UI")]
    public TextMeshProUGUI statsSummaryText; // e.g., "Record: 2W - 1L (66.7%)"

    [Header("Match History Modal (Optional)")]
    public GameObject historyPanel;
    public Transform matchListContainer;     // Content object inside a ScrollView
    public GameObject matchRowPrefab;        // Simple UI prefab with a TextMeshProUGUI child

    private string gameApiUrl = "https://localhost:7175/api/Game";
    private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private class PlayerHistoryDto
    {
        public string UserId { get; set; }
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public double WinRate { get; set; }
        public List<MatchHistoryItemDto> Matches { get; set; }
    }

    private class MatchHistoryItemDto
    {
        public string GameId { get; set; }
        public string OpponentId { get; set; }
        public string OpponentUsername { get; set; }
        public bool Won { get; set; }
        public string Result { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
    }

    async void Start()
    {
        if (historyPanel != null)
            historyPanel.SetActive(false);

        await RefreshStatsAsync();
    }

    public async void OnRefreshClicked()
    {
        await RefreshStatsAsync();
    }

    public async void OnOpenHistoryClicked()
    {
        if (historyPanel != null)
            historyPanel.SetActive(true);

        await RefreshStatsAsync();
    }

    public void OnCloseHistoryClicked()
    {
        if (historyPanel != null)
            historyPanel.SetActive(false);
    }

    public async Task RefreshStatsAsync()
    {
        if (GameSettings.Instance == null || string.IsNullOrEmpty(GameSettings.Instance.localPlayerId))
        {
            if (statsSummaryText != null)
                statsSummaryText.text = "Record: --";
            return;
        }

        try
        {
            string url = $"{gameApiUrl}/history/{GameSettings.Instance.localPlayerId}";
            HttpResponseMessage response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Debug.LogWarning($"Failed to load match history: {response.StatusCode}");
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var history = JsonSerializer.Deserialize<PlayerHistoryDto>(json, options);

            if (history == null) return;

            if (statsSummaryText != null)
            {
                statsSummaryText.text = $"Record: {history.Wins}W - {history.Losses}L ({history.WinRate:0.#}%)";
            }

            PopulateMatchList(history.Matches);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error loading match history: {ex.Message}");
        }
    }

    private void PopulateMatchList(List<MatchHistoryItemDto> matches)
    {
        if (matchListContainer == null || matchRowPrefab == null) return;

        // Clear existing rows
        foreach (Transform child in matchListContainer)
        {
            Destroy(child.gameObject);
        }

        if (matches == null || matches.Count == 0)
        {
            GameObject emptyRow = Instantiate(matchRowPrefab, matchListContainer);
            var tmp = emptyRow.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.text = "No completed matches yet.";
            return;
        }

        foreach (var match in matches)
        {
            GameObject row = Instantiate(matchRowPrefab, matchListContainer);
            var tmp = row.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null)
            {
                string dateStr = (match.EndedAt ?? match.StartedAt).ToLocalTime().ToString("MM/dd HH:mm");
                string colorHex = match.Won ? "#4CAF50" : "#F44336"; // Green for Win, Red for Loss
                tmp.text = $"<color={colorHex}><b>{match.Result.ToUpper()}</b></color>  vs  {match.OpponentUsername}   <size=80%>({dateStr})</size>";
            }
        }
    }
}