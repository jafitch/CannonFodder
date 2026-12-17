
using IMJF.CannonFodder.MAUI.Models.Dtos;
using System.Net.Http.Json;
using System.Text.Json;

namespace IMJF.CannonFodder.MAUI.Services
{
    public class GameApiService
    {
        private readonly HttpClient client;

        private const string BaseUrl = "https://localhost:7175/api/Game/";
        private const string ShipTypeUrl = "https://localhost:7175/api/ShipType";

        public GameApiService()
        {
            client = new HttpClient();
        }

        // Get games that are waiting for another player
        public async Task<List<GameLobbyDto>?> GetJoinableGamesAsync(Guid userId)
        {
            return await client.GetFromJsonAsync<List<GameLobbyDto>>(
                BaseUrl + $"joinable?userId={userId}");
        }

        // Create a new game
        public async Task<GameLobbyDto?> CreateGameAsync(CreateGameRequest request)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync(
                BaseUrl + "create", request);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<GameLobbyDto>();
        }

        // Join an existing game
        public async Task<GameLobbyDto?> JoinGameAsync(JoinGameRequest request)
        {
            HttpResponseMessage response = await client.PutAsJsonAsync(
                BaseUrl + "join", request);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<GameLobbyDto>();
        }

        // Forfeit a game

        public async Task ForfeitGameAsync(ForfeitGameRequest request)
        {
            HttpResponseMessage response = await client.PutAsJsonAsync(
                BaseUrl + "forfeit", request);

            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(responseBody);
            }
        }

        // Get a player's game history
        public async Task<PlayerHistoryDto?> GetHistoryAsync(Guid userId)
        {
            return await client.GetFromJsonAsync<PlayerHistoryDto>(
                BaseUrl + $"history/{userId}");
        }

        public async Task<List<ShipTypeDto>> GetShipTypesAsync()
        {
            try
            {
                var ships = await client.GetFromJsonAsync<List<ShipTypeDto>>(
                    ShipTypeUrl) ?? new List<ShipTypeDto>();

                return ships.Where(s => s.Size > 0).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ship types: {ex.Message}");
                return new List<ShipTypeDto>();
            }
        }

        public async Task<bool> PlaceFleetAsync(PlaceFleetRequest request)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync(
                "https://localhost:7175/api/Ship/place-fleet",
                request);

            string responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Fleet Status: {response.StatusCode}");
            Console.WriteLine($"Fleet Response: {responseBody}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(responseBody);
            }

            return true;
        }

        public async Task<GameLobbyDto?> CreateComputerGameAsync(CreateGameRequest request)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync(
                BaseUrl + "create-computer", request);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<GameLobbyDto>();
        }

        public async Task<FireResultDto?> FireShotAsync(FireShotRequest request)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync(
                "https://localhost:7175/api/Move/fire",
                request);

            string responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Fire Shot Status: {response.StatusCode}");
            Console.WriteLine($"Fire Shot Response: {responseBody}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(responseBody);
            }

            return await response.Content.ReadFromJsonAsync<FireResultDto>();
        }

        public async Task<FleetStatusDto?> GetFleetStatusAsync(Guid gameId)
        {
            return await client.GetFromJsonAsync<FleetStatusDto>(
                $"https://localhost:7175/api/Ship/status/{gameId}");
        }

        public async Task<List<GameMoveDto>> GetGameMovesAsync(Guid gameId)
        {
            return await client.GetFromJsonAsync<List<GameMoveDto>>(
                $"https://localhost:7175/api/Move/game/{gameId}")
                ?? new List<GameMoveDto>();
        }

        public async Task<List<FleetShipDto>> GetPlayerFleetAsync(
    Guid gameId,
    Guid userId)
        {
            return await client.GetFromJsonAsync<List<FleetShipDto>>(
                $"https://localhost:7175/api/Ship/fleet/{gameId}/{userId}")
                ?? new List<FleetShipDto>();
        }

        public async Task<FireResultDto?> ComputerTurnAsync(Guid gameId)
        {
            HttpResponseMessage response = await client.PostAsync(
                $"https://localhost:7175/api/Move/computer-turn/{gameId}",
                null);

            string responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Computer Turn Status: {response.StatusCode}");
            Console.WriteLine($"Computer Turn Response: {responseBody}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(responseBody);
            }

            return await response.Content.ReadFromJsonAsync<FireResultDto>();
        }
    }
}
