using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using System;
using UnityEngine.Networking;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public enum TileState
{
    Water,
    Ship,
    Miss,
    Hit
}
public enum GameState { Setup, WaitingForOpponent, PlayerTurn, OpponentTurn, GameOver }
public class GameBoard
{
    public TileState[,] grid;
    private int boardSize = 10;

    public GameBoard()
    { 
        grid = new TileState[boardSize, boardSize];
    }

    public bool ReceiveAttack(int x, int y)
    {
        TileState currentState = grid[x, y];

        if (currentState == TileState.Ship)
        {
            grid[x, y] = TileState.Hit;
            Debug.Log($"Direct hit at {x}, {y}!");
            return true;
        }
        else if (currentState == TileState.Water)
        {
            grid[x, y] = TileState.Miss;
            Debug.Log($"Splash! Missed at {x}, {y}.");
            return false;
        }
        else
        {
            Debug.Log($"Coordinate {x}, {y} was already attacked!");
            return false;
        }
    }
}

public class GameManager : MonoBehaviour
{
    private GameBoard playerBoard;
    private GameBoard enemyBoard;
    public static GameManager Instance;
    void Awake()
    {
        if (Instance == null) Instance = this;
    }
    public GameState currentState = GameState.Setup;
    public bool isHorizontal = true; // True = left-to-right, False = top-to-bottom
    [Header("UI Dialog Overlay")]
    public GameObject dialogOverlay;
    public TextMeshProUGUI dialogText;
    [Header("Match HUD (Optional)")]
    public TextMeshProUGUI fleetStatusText; // e.g., "Your Fleet: 4/5 | partner: 3/5"

    [Header("Game Over Overlay (Optional)")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverTitleText;   // "VICTORY!" or "DEFEAT!"
    public TextMeshProUGUI gameOverMessageText; // Reason (all ships sunk or forfeit)

    private HashSet<string> announcedMySunkShips = new HashSet<string>();
    [Header("Win/Loss Tracking")]
    private int totalHitsToWin = 0;
    private int playerHitCount = 0;
    private int enemyHitCount = 0;

    [Header("Fleet Setup")]
    public GameObject[] shipPrefabs; // Array to hold your 5 ship prefabs in the Inspector
    private int currentShipIndex = 0; // Tracks which ship we are currently placing

    [Header("Fleet Setup UI")]
    public GameObject fleetSetupPanel; // Optional parent panel holding both buttons
    public Button lockInFleetButton;
    public Button resetFleetButton;

    private List<GameObject> spawnedShipObjects = new List<GameObject>();

    [Header("Combat Visuals")]
    public GameObject hitMarkerPrefab;  // e.g., Red Skull
    public GameObject missMarkerPrefab; // e.g., Splash or Black X
    public Vector2 mapGridOrigin;       // Bottom-left of your tan treasure map (0,0)

    [Header("Ghost Preview")]
    public GameObject highlightPrefab;
    private GameObject[] highlightTiles;

    [Header("Game State")]
    public bool isSetupPhase = true;

    // We can define the lengths of the standard 5 ships here to match the prefabs
    private int[] shipLengths = { 5, 4, 3, 3, 2 };
    // Must match the exact Name column in your SQL Server tblShipTypes table, in the same order as shipPrefabs & shipLengths
    [Header("API Ship Sync")]
    public string[] shipTypeNames = { "Dread Kraken", "Iron Maiden", "Sea Serpent", "Reaper", "Cutlass" };

    private string shipApiUrl = "https://localhost:7175/api/ship";
    private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });
    private string moveApiUrl = "https://localhost:7175/api/move";

    private class FireResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
        public string Result { get; set; }
        public bool IsSunk { get; set; }
        public string SunkShipName { get; set; }
        public bool IsGameOver { get; set; }
        public string WinnerId { get; set; }
        public bool User1Turn { get; set; }
    }
    private HashSet<string> renderedMoveIds = new HashSet<string>();

    private class GameMoveDto
    {
        public string Id { get; set; }
        public string GameId { get; set; }
        public string AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public string Result { get; set; }
        public bool IsHit { get; set; }
    }
    private List<ShipPlacementPayload> placedShips = new List<ShipPlacementPayload>();

    private class CoordinatePayload
    {
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
    }

    private class ShipPlacementPayload
    {
        public string ShipTypeName { get; set; }
        public List<CoordinatePayload> Coordinates { get; set; } = new List<CoordinatePayload>();
    }

    private class FleetShipDto
    {
        public string ShipId { get; set; }
        public string ShipTypeId { get; set; }
        public string ShipTypeName { get; set; }
        public int Size { get; set; }
        public bool IsSunk { get; set; }
        public List<CoordinatePayload> Coordinates { get; set; } = new List<CoordinatePayload>();
    }
    private class FleetStatusDto
    {
        public string GameId { get; set; }
        public string GameState { get; set; }
        public string WinnerId { get; set; }
        public bool User1Turn { get; set; }

        public string User1Id { get; set; }
        public string User1Username { get; set; }
        public bool User1Ready { get; set; }
        public int User1ShipsRemaining { get; set; }
        public List<string> User1SunkShips { get; set; }

        public string User2Id { get; set; }
        public string User2Username { get; set; }
        public bool User2Ready { get; set; }
        public int User2ShipsRemaining { get; set; }
        public List<string> User2SunkShips { get; set; }

        public bool BothReady { get; set; }
    }
    private int FlipY(int y) => 9 - y;
    // Optional: To help center the sprite on the grid
    public float tileSize = 1f;
    public Transform bottomLeftOceanTile;
    public Transform bottomLeftMapTile;
    async void Start()
    {
        // 1. ALWAYS DO THIS: Setup internal boards, hit tracking, and object pools
        playerBoard = new GameBoard();
        enemyBoard = new GameBoard();

        foreach (int length in shipLengths)
        {
            totalHitsToWin += length;
        }

        highlightTiles = new GameObject[5];
        for (int i = 0; i < 5; i++)
        {
            highlightTiles[i] = Instantiate(highlightPrefab);
            highlightTiles[i].SetActive(false);
        }

        // 2. MULTIPLAYER API ROUTER: Check if this player already placed their fleet
        if (GameSettings.Instance != null && !string.IsNullOrEmpty(GameSettings.Instance.activeGameId))
        {
            await LoadPlayerFleetFromApi();
        }
        else
        {
            // -- LOCAL / SINGLE-PLAYER FALLBACK --
            SetSetupUiVisible(true);
            isSetupPhase = true;
            currentState = GameState.Setup;
            ShowDialog("Place your ships!", 3f);
        }
    }

    void Update()
    {
        if (currentState==GameState.Setup && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.R)))
        {
            isHorizontal = !isHorizontal;
            ClearGhostPreview(); // Clear the old orientation
        }
    }

    bool CanPlaceShipOnBoard(GameBoard board, int startX, int startY, int length, bool horizontal)
    {
        for (int i = 0; i < length; i++)
        {
            int checkX = horizontal ? startX + i : startX;
            int checkY = horizontal ? startY : startY + i;

            if (checkX >= 10 || checkY >= 10) return false;
            if (board.grid[checkX, checkY] == TileState.Ship) return false;
        }
        return true;
    }

    public async void OceanTileClicked(int x, int y)
    {
        if (currentState == GameState.Setup && currentShipIndex < shipLengths.Length)
        {
            int length = shipLengths[currentShipIndex];

            if (CanPlaceShipOnBoard(playerBoard, x, y, length, isHorizontal))
            {
                var coords = new List<CoordinatePayload>();

                for (int i = 0; i < length; i++)
                {
                    int placeX = isHorizontal ? x + i : x;
                    int placeY = isHorizontal ? y : y + i;
                    playerBoard.grid[placeX, placeY] = TileState.Ship;

                    // Remember: Y = RowCoord, X = ColCoord
                    coords.Add(new CoordinatePayload
                    {
                        RowCoord = placeY,
                        ColCoord = placeX,
                        IsHit = false
                    });
                }

                placedShips.Add(new ShipPlacementPayload
                {
                    ShipTypeName = shipTypeNames[currentShipIndex],
                    Coordinates = coords
                });

                SpawnShipVisual(x, y, length, isHorizontal, currentShipIndex);
                currentShipIndex++;

                if (resetFleetButton != null)
                    resetFleetButton.interactable = true;

                if (currentShipIndex >= shipLengths.Length)
                {
                    ClearGhostPreview();

                    if (lockInFleetButton != null)
                        lockInFleetButton.interactable = true;

                    ShowDialog("All ships placed! Click 'Lock In Fleet' to begin, or 'Reset' to redo.", 0f);
                }
            }
        }
    }

    private void SpawnShipVisual(int x, int y, int length, bool horizontal, int index)
    {
        if (shipPrefabs.Length <= index || shipPrefabs[index] == null) return;

        // Map array X to world X, and array Y to world Z
        float xPos = bottomLeftOceanTile.position.x + (x * tileSize);
        float zPos = bottomLeftOceanTile.position.z + (y * tileSize);

        if (horizontal)
        {
            xPos += (length - 1) * 0.5f * tileSize;
        }
        else
        {
            zPos += (length - 1) * 0.5f * tileSize;
        }

        // Spawn at Y = 0.1f so it sits slightly above your water tiles
        Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos);
        GameObject newShip = Instantiate(shipPrefabs[index], spawnPos, shipPrefabs[index].transform.rotation);
        spawnedShipObjects.Add(newShip);

        ShipController controller = newShip.GetComponent<ShipController>();
        if (controller != null) controller.SetOrientation(horizontal);
    }

    public async void PlayerFiresAttack(int targetX, int targetY)
    {
        if (currentState != GameState.PlayerTurn) return;

        // --- MULTIPLAYER API MODE ---
        if (GameSettings.Instance != null && !string.IsNullOrEmpty(GameSettings.Instance.activeGameId))
        {
            currentState = GameState.OpponentTurn; // Lock immediately to prevent double-firing
            ClearGhostPreview();

            try
            {
                var payload = new
                {
                    gameId = GameSettings.Instance.activeGameId,
                    attackUserId = GameSettings.Instance.localPlayerId,
                    rowCoord = FlipY(targetY), // Y = RowCoord
                    colCoord = targetX  // X = ColCoord
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                );

                HttpResponseMessage response = await httpClient.PostAsync($"{moveApiUrl}/fire", content);
                string json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<FireResultDto>(json, options);

                if (response.IsSuccessStatusCode && result != null && result.Success)
                {
                    // Single source of truth for spawning the marker and updating hit counts
                    await SyncMovesFromApiAsync();

                    if (result.IsGameOver || currentState == GameState.GameOver)
                    {
                        TriggerGameOver("VICTORY!", result.Message);
                    }
                    else if (GameSettings.Instance.currentMode == GameMode.VsGemini)
                    {
                        _ = TriggerComputerTurnAsync();
                    }
                    else
                    {
                        ShowDialog($"{result.Message} Waiting for opponent...", 0f);
                        _ = PollOpponentTurnAsync();
                    }
                }
                else
                {
                    Debug.LogWarning($"Shot rejected: {result?.Message ?? json}");
                    ShowDialog(result?.Message ?? "Invalid shot.", 2f);
                    currentState = GameState.PlayerTurn;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error firing shot: {ex.Message}");
                ShowDialog("Connection error firing shot!", 2f);
                currentState = GameState.PlayerTurn;
            }

            return;
        }

        // INTERCEPT NETWORK MODE (SignalR)
        if (GameSettings.Instance != null && GameSettings.Instance.currentMode == GameMode.VsMaui)
        {
            ShowDialog("Shot fired! Waiting for opponent...", 3f);
            currentState = GameState.OpponentTurn; // Lock the board

            if (SignalRManager.Instance != null)
            {
                SignalRManager.Instance.SendAttack(targetY, targetX); // Y = Row, X = Col
            }
            return; // STOP! Wait for the server to reply before spawning pegs.
        }

        // --- LOCAL SINGLE PLAYER / AI LOGIC BELOW ---
        bool isHit = enemyBoard.ReceiveAttack(targetX, targetY);

        float xPos = bottomLeftMapTile.position.x + (targetX * tileSize);
        float zPos = bottomLeftMapTile.position.z + (targetY * tileSize);
        Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos);

        if (isHit)
        {
            if (hitMarkerPrefab != null)
            {
                Instantiate(hitMarkerPrefab, spawnPos, hitMarkerPrefab.transform.rotation);
            }

            playerHitCount++;
            ShowDialog("Direct hit!", 1.5f);

            if (playerHitCount >= totalHitsToWin)
            {
                currentState = GameState.GameOver;
                ShowDialog("VICTORY! You have sunk the enemy fleet!", 3f);
                return;
            }
        }
        else
        {
            if (missMarkerPrefab != null)
            {
                Instantiate(missMarkerPrefab, spawnPos, missMarkerPrefab.transform.rotation);
            }
            ShowDialog("Missed!", 1.5f);
        }

        currentState = GameState.OpponentTurn;

        if (GameSettings.Instance != null && GameSettings.Instance.currentMode == GameMode.VsGemini)
        {
            ShowDialog("Shot fired! AI is thinking...", 3f);
            StartCoroutine(OpponentThinkingRoutine());
        }
    }
    private async Task SyncMovesFromApiAsync()
    {
        try
        {
            string url = $"{moveApiUrl}/game/{GameSettings.Instance.activeGameId}";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return;

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var moves = JsonSerializer.Deserialize<List<GameMoveDto>>(json, options);
            if (moves == null) return;

            foreach (var move in moves)
            {
                // Skip moves we've already drawn on the board
                if (!renderedMoveIds.Add(move.Id)) continue;

                bool isMyShot = string.Equals(
                    move.AttackUserId,
                    GameSettings.Instance.localPlayerId,
                    StringComparison.OrdinalIgnoreCase);

                int unityX = move.ColCoord;
                int unityY = FlipY(move.RowCoord);

                Transform origin = isMyShot ? bottomLeftMapTile : bottomLeftOceanTile;
                float xPos = origin.position.x + (unityX * tileSize);
                float zPos = origin.position.z + (unityY * tileSize);
                Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos);

                GameObject prefab = move.IsHit ? hitMarkerPrefab : missMarkerPrefab;
                if (prefab != null)
                    Instantiate(prefab, spawnPos, prefab.transform.rotation);

                if (isMyShot)
                {
                    enemyBoard.grid[unityX, unityY] = move.IsHit ? TileState.Hit : TileState.Miss;
                    if (move.IsHit) playerHitCount++;
                }
                else
                {
                    playerBoard.grid[unityX, unityY] = move.IsHit ? TileState.Hit : TileState.Miss;
                    if (move.IsHit) enemyHitCount++;
                }
            }

            if (playerHitCount >= totalHitsToWin)
            {
                currentState = GameState.GameOver;
                ShowDialog("VICTORY! You have sunk the enemy fleet!", 0f);
            }
            else if (enemyHitCount >= totalHitsToWin)
            {
                currentState = GameState.GameOver;
                ShowDialog("DEFEAT! The opponent has sunk your fleet!", 0f);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error syncing moves: {ex.Message}");
        }
    }

    private async Task PollOpponentTurnAsync()
    {
        string statusUrl = $"{shipApiUrl}/status/{GameSettings.Instance.activeGameId}";
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        while (this != null && currentState == GameState.OpponentTurn)
        {
            await Task.Delay(2000);
            if (this == null || currentState != GameState.OpponentTurn) return;

            try
            {
                await SyncMovesFromApiAsync();
                if (currentState == GameState.GameOver) return;

                HttpResponseMessage response = await httpClient.GetAsync(statusUrl);
                if (!response.IsSuccessStatusCode) continue;

                string json = await response.Content.ReadAsStringAsync();
                var status = JsonSerializer.Deserialize<FleetStatusDto>(json, options);
                if (status == null) continue;
                ApplyMatchStatusUI(status);

                if (CheckForGameOverFromStatus(status))
                    return;

                bool isPlayer1 = string.Equals(
                    GameSettings.Instance.localPlayerId,
                    status.User1Id,
                    StringComparison.OrdinalIgnoreCase);

                bool isMyTurn = (isPlayer1 && status.User1Turn) || (!isPlayer1 && !status.User1Turn);

                if (isMyTurn)
                {
                    currentState = GameState.PlayerTurn;
                    ShowDialog("Your turn to fire!", 2.5f);
                    return;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error polling opponent turn: {ex.Message}");
            }
        }
    }
    private async Task TriggerComputerTurnAsync()
    {
        try
        {
            ShowDialog("Captain Gemini is plotting...", 0f);
            await Task.Delay(800);

            string url = $"{moveApiUrl}/computer-turn/{GameSettings.Instance.activeGameId}";
            HttpResponseMessage response = await httpClient.PostAsync(url, null);

            if (!response.IsSuccessStatusCode)
            {
                string err = await response.Content.ReadAsStringAsync();
                Debug.LogError($"Computer turn failed ({(int)response.StatusCode}): {err}");
                ShowDialog("Gemini misfired! Your turn.", 2.5f);
                currentState = GameState.PlayerTurn;
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<FireResultDto>(json, options);

            await SyncMovesFromApiAsync();

            // Keep the fleet counter HUD & sunk-ship alerts updated
            HttpResponseMessage statusResp = await httpClient.GetAsync($"{shipApiUrl}/status/{GameSettings.Instance.activeGameId}");
            if (statusResp.IsSuccessStatusCode)
            {
                var status = JsonSerializer.Deserialize<FleetStatusDto>(await statusResp.Content.ReadAsStringAsync(), options);
                ApplyMatchStatusUI(status);
            }

            if (result != null && (result.IsGameOver || currentState == GameState.GameOver))
            {
                TriggerGameOver("DEFEAT!", "Captain Gemini sank your fleet!");
            }
            else
            {
                ShowDialog($"Gemini: {result?.Message ?? "Fired!"} Your turn!", 2.5f);
                currentState = GameState.PlayerTurn;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error on computer turn: {ex.Message}");
            currentState = GameState.PlayerTurn;
        }
    }
    public void UpdateGhostPreview(int hoverX, int hoverY)
    {
        if (currentState != GameState.Setup || currentShipIndex >= shipLengths.Length) return;

        int length = shipLengths[currentShipIndex];

        // Check if the spot is valid so we know what color to make it
        bool isValid = CanPlaceShipOnBoard(playerBoard, hoverX, hoverY, length, isHorizontal);
        Color previewColor = isValid ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f); // Green or Red

        for (int i = 0; i < 5; i++)
        {
            if (i < length)
            {
                int placeX = isHorizontal ? hoverX + i : hoverX;
                int placeY = isHorizontal ? hoverY : hoverY + i;

                // Hide the square if it hangs off the edge of the board
                if (placeX >= 10 || placeY >= 10 || placeX < 0 || placeY < 0)
                {
                    highlightTiles[i].SetActive(false);
                    continue;
                }

                // Map to world position based on your bottom-left tile
                float xPos = bottomLeftOceanTile.position.x + (placeX * tileSize);
                float zPos = bottomLeftOceanTile.position.z + (placeY * tileSize);

                highlightTiles[i].transform.position = new Vector3(xPos, 1.5f, zPos); // 0.15f keeps it above the water
                highlightTiles[i].GetComponent<SpriteRenderer>().color = previewColor;
                highlightTiles[i].SetActive(true);
            }
            else
            {
                highlightTiles[i].SetActive(false);
            }
        }
    }

    public void ClearGhostPreview()
    {
        if (highlightTiles == null) return;
        foreach (var tile in highlightTiles)
        {
            if (tile != null) tile.SetActive(false);
        }
    }
    private void PlaceEnemyShips()
    {
        for (int i = 0; i < shipLengths.Length; i++)
        {
            bool placed = false;
            int length = shipLengths[i];

            while (!placed)
            {
                // Pick a random grid coordinate (0 to 9) and a random rotation
                int randomX = UnityEngine.Random.Range(0, 10);
                int randomY = UnityEngine.Random.Range(0, 10);
                bool randomHorizontal = UnityEngine.Random.value > 0.5f;

                // Check if this random spot is valid on the enemy board
                if (CanPlaceShipOnBoard(enemyBoard, randomX, randomY, length, randomHorizontal))
                {
                    // Lock the ship into the grid array
                    for (int j = 0; j < length; j++)
                    {
                        int placeX = randomHorizontal ? randomX + j : randomX;
                        int placeY = randomHorizontal ? randomY : randomY + j;
                        enemyBoard.grid[placeX, placeY] = TileState.Ship;
                    }
                    placed = true;
                }
            }
        }
        Debug.Log("The Dread Kraken and enemy fleet have been deployed!");
    }
    private IEnumerator OpponentThinkingRoutine()
    {
        // 1. Wait for 1.5 seconds to simulate thinking or network delay
        yield return new WaitForSeconds(1.5f);

        bool validShot = false;
        int targetX = 0;
        int targetY = 0;

        // 2. Keep picking random spots until we find one that hasn't been shot yet
        while (!validShot)
        {
            targetX = UnityEngine.Random.Range(0, 10);
            targetY = UnityEngine.Random.Range(0, 10);

            TileState state = playerBoard.grid[targetX, targetY];
            // Only fire if the tile is still untouched Water or an unhit Ship
            if (state == TileState.Water || state == TileState.Ship)
            {
                validShot = true;
            }
        }

        // 3. Determine Hit or Miss on your Ocean Board
        bool isHit = false;
        if (playerBoard.grid[targetX, targetY] == TileState.Ship)
        {
            playerBoard.grid[targetX, targetY] = TileState.Hit;
            isHit = true;
            enemyHitCount++; // <--- Add this!
            ShowDialog($"Enemy hit your fleet at {targetX}, {targetY}!", 2f);

            if (enemyHitCount >= totalHitsToWin) // <--- Add this check!
            {
                currentState = GameState.GameOver;
                ShowDialog("DEFEAT! The Dread Kraken has sunk your fleet!", 3f);

                // Spawn the final marker before ending
                float finalX = bottomLeftOceanTile.position.x + (targetX * tileSize);
                float finalZ = bottomLeftOceanTile.position.z + (targetY * tileSize);
                if (hitMarkerPrefab != null)
                    Instantiate(hitMarkerPrefab, new Vector3(finalX, 1.5f, finalZ), hitMarkerPrefab.transform.rotation);

                yield break; // <--- This immediately stops the Coroutine so it doesn't give you your turn back
            }
        }
        else
        {
            playerBoard.grid[targetX, targetY] = TileState.Miss;
            ShowDialog($"Enemy missed at {targetX}, {targetY}.", 2f);
        }

        // 4. Calculate the physical spawn position on the OCEAN board
        float xPos = bottomLeftOceanTile.position.x + (targetX * tileSize);
        float zPos = bottomLeftOceanTile.position.z + (targetY * tileSize);
        Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos); // 1.5f height

        // 5. Spawn the visual marker
        if (isHit && hitMarkerPrefab != null)
        {
            Instantiate(hitMarkerPrefab, spawnPos, hitMarkerPrefab.transform.rotation);
        }
        else if (!isHit && missMarkerPrefab != null)
        {
            Instantiate(missMarkerPrefab, spawnPos, missMarkerPrefab.transform.rotation);
        }

        // 6. Give control back to the player
        currentState = GameState.PlayerTurn;
        ShowDialog("It is your turn again!", 2f);
    }
    public void UpdateMapPreview(int hoverX, int hoverY)
    {
        if (currentState != GameState.PlayerTurn) return;

        // Check if we already shot here
        TileState state = enemyBoard.grid[hoverX, hoverY];
        bool isValidTarget = (state == TileState.Water || state == TileState.Ship);

        Color previewColor = isValidTarget ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);

        float xPos = bottomLeftMapTile.position.x + (hoverX * tileSize);
        float zPos = bottomLeftMapTile.position.z + (hoverY * tileSize);

        // Reuse the first square from the ocean preview array
        highlightTiles[0].transform.position = new Vector3(xPos, 1.5f, zPos);
        highlightTiles[0].GetComponent<SpriteRenderer>().color = previewColor;
        highlightTiles[0].SetActive(true);

        // Hide the other 4 squares
        for (int i = 1; i < 5; i++)
        {
            highlightTiles[i].SetActive(false);
        }
    }
    private Coroutine dialogCoroutine;

    public void ShowDialog(string message, float duration = 2f)
    {
        if (dialogCoroutine != null)
            StopCoroutine(dialogCoroutine);

        dialogCoroutine = StartCoroutine(DialogRoutine(message, duration));
    }

    private IEnumerator DialogRoutine(string message, float duration)
    {
        dialogOverlay.SetActive(true);
        dialogText.text = message;

        // Wait for the specified duration (or leave it up forever if duration is 0)
        if (duration > 0)
        {
            yield return new WaitForSeconds(duration);
            dialogOverlay.SetActive(false);
        }
    }
    public void RebuildBoardFromSave(List<MoveDTO> pastMoves)
    {
        foreach (var move in pastMoves)
        {
            // If it was Player 1's move, spawn a marker on the enemy board
            if (move.AttackUserId == GameSettings.Instance.localPlayerId)
            {
                // ColCoord is X (Left/Right), RowCoord is Z (Forward/Back)
                float xPos = bottomLeftMapTile.position.x + (move.ColCoord * tileSize);
                float zPos = bottomLeftMapTile.position.z + (move.RowCoord * tileSize);
                Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos);

                GameObject prefab = move.IsHit ? hitMarkerPrefab : missMarkerPrefab;
                Instantiate(prefab, spawnPos, prefab.transform.rotation);

                if (move.IsHit) playerHitCount++;
            }
            else
            {
                // Do the same for Player 2's moves on your ocean board
            }
        }

        // Resume the game!
        ShowDialog("Game Resumed!", 2f);
    }
    private IEnumerator FetchPastMoves(string gameId)
    {
        ShowDialog("Loading saved game...", 0f); // 0f keeps it on screen

        // Note: You will need to ensure your MoveController has an endpoint that filters by GameId!
        string url = $"http://localhost:5000/api/move/game/{gameId}";

        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // Send the request and yield until the API responds
            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"API Error: {webRequest.error}");
                ShowDialog("Error loading save!", 3f);
            }
            else
            {
                // Grab the raw JSON array string from your API
                string jsonResponse = webRequest.downloadHandler.text;

                // Wrap it so Unity's JsonUtility can deserialize it
                string wrappedJson = "{\"Items\":" + jsonResponse + "}";
                MoveListWrapper savePayload = JsonUtility.FromJson<MoveListWrapper>(wrappedJson);

                if (savePayload != null && savePayload.Items != null)
                {
                    RebuildBoardFromSave(savePayload.Items);
                }
                else
                {
                    ShowDialog("No previous moves found.", 2f);
                }
            }
        }
    }
    public void ProcessEnemyAttack(int rowCoord, int colCoord)
    {
        // Remember: colCoord maps to X, rowCoord maps to Y
        bool isHit = playerBoard.ReceiveAttack(colCoord, rowCoord);

        // Calculate the physical spawn position on the OCEAN board
        float xPos = bottomLeftOceanTile.position.x + (colCoord * tileSize);
        float zPos = bottomLeftOceanTile.position.z + (rowCoord * tileSize);
        Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos);

        // Spawn the visual marker and update hit counts
        if (isHit)
        {
            if (hitMarkerPrefab != null) Instantiate(hitMarkerPrefab, spawnPos, hitMarkerPrefab.transform.rotation);
            enemyHitCount++;
            ShowDialog($"Opponent hit your fleet at Row: {rowCoord}, Col: {colCoord}!", 2f);

            if (enemyHitCount >= totalHitsToWin)
            {
                currentState = GameState.GameOver;
                ShowDialog("DEFEAT! The opponent has sunk your fleet!", 3f);
                return; // Stop here so the turn doesn't pass back
            }
        }
        else
        {
            if (missMarkerPrefab != null) Instantiate(missMarkerPrefab, spawnPos, missMarkerPrefab.transform.rotation);
            ShowDialog($"Opponent missed at Row: {rowCoord}, Col: {colCoord}.", 2f);
        }

        // Give control back to the local Unity player
        currentState = GameState.PlayerTurn;
        ShowDialog("It is your turn again!", 2f);
    }
    public void SpawnNetworkHitMarker(int rowCoord, int colCoord, bool isHit)
    {
        // Convert Row/Col back to X/Y for your map math
        int targetX = colCoord;
        int targetY = rowCoord;

        float xPos = bottomLeftMapTile.position.x + (targetX * tileSize);
        float zPos = bottomLeftMapTile.position.z + (targetY * tileSize);
        Vector3 spawnPos = new Vector3(xPos, 1.5f, zPos);

        if (isHit)
        {
            if (hitMarkerPrefab != null)
            {
                Instantiate(hitMarkerPrefab, spawnPos, hitMarkerPrefab.transform.rotation);
            }

            playerHitCount++;
            if (playerHitCount >= totalHitsToWin)
            {
                currentState = GameState.GameOver;
                ShowDialog("VICTORY! You have sunk the enemy fleet!", 3f);
            }
        }
        else
        {
            if (missMarkerPrefab != null)
            {
                Instantiate(missMarkerPrefab, spawnPos, missMarkerPrefab.transform.rotation);
            }
        }
    }
    private async Task SavePlayerFleetToApi()
    {
        try
        {
            ShowDialog("Saving fleet...", 0f);

            var payload = new
            {
                gameId = GameSettings.Instance.activeGameId,
                userId = GameSettings.Instance.localPlayerId,
                ships = placedShips.Select(s => new ShipPlacementPayload
                {
                    ShipTypeName = s.ShipTypeName,
                    Coordinates = s.Coordinates.Select(c => new CoordinatePayload
                    {
                        RowCoord = FlipY(c.RowCoord),
                        ColCoord = c.ColCoord,
                        IsHit = c.IsHit
                    }).ToList()
                }).ToList()
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await httpClient.PostAsync($"{shipApiUrl}/place-fleet", content);

            if (response.IsSuccessStatusCode)
            {
                await WaitForOpponentFleetAsync();
            }
            else
            {
                string err = await response.Content.ReadAsStringAsync();
                Debug.LogError($"Failed to save fleet: {err}");
                ShowDialog("Error saving fleet!", 3f);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error saving fleet: {ex.Message}");
            ShowDialog("Connection error saving fleet!", 3f);
        }
    }

    private async Task LoadPlayerFleetFromApi()
    {
        try
        {
            string url = $"{shipApiUrl}/fleet/{GameSettings.Instance.activeGameId}/{GameSettings.Instance.localPlayerId}";
            HttpResponseMessage response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Debug.LogError($"Failed to load fleet: {await response.Content.ReadAsStringAsync()}");
                isSetupPhase = true;
                currentState = GameState.Setup;
                ShowDialog("Place your ships!", 3f);
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var fleet = JsonSerializer.Deserialize<List<FleetShipDto>>(json, options);

            if (fleet == null || fleet.Count == 0)
            {
                SetSetupUiVisible(true);
                isSetupPhase = true;
                currentState = GameState.Setup;
                ShowDialog("Place your ships!", 3f);
                return;
            }

            // Rebuild playerBoard and respawn ship visuals (SyncMovesFromApiAsync will draw hit/miss markers)
            foreach (var ship in fleet)
            {
                if (ship.Coordinates == null || ship.Coordinates.Count == 0) continue;

                foreach (var c in ship.Coordinates)
                {
                    int unityY = FlipY(c.RowCoord);
                    playerBoard.grid[c.ColCoord, unityY] = c.IsHit ? TileState.Hit : TileState.Ship;
                }

                int startX = ship.Coordinates.Min(c => c.ColCoord);
                int startY = ship.Coordinates.Min(c => FlipY(c.RowCoord)); // Bottom-most Unity tile for vertical ships
                bool horizontal = ship.Coordinates.Count > 1 &&
                                  ship.Coordinates.All(c => c.RowCoord == ship.Coordinates[0].RowCoord);

                int prefabIndex = Array.FindIndex(shipTypeNames,
                    n => n.Equals(ship.ShipTypeName, StringComparison.OrdinalIgnoreCase));

                if (prefabIndex < 0)
                    prefabIndex = Array.IndexOf(shipLengths, ship.Size);

                if (prefabIndex >= 0)
                    SpawnShipVisual(startX, startY, ship.Size, horizontal, prefabIndex);
            }

            currentShipIndex = shipLengths.Length;
            isSetupPhase = false;
            SetSetupUiVisible(false);
            await WaitForOpponentFleetAsync();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error loading fleet: {ex.Message}");
            isSetupPhase = true;
            currentState = GameState.Setup;
            ShowDialog("Place your ships!", 3f);
        }
    }
    private async Task WaitForOpponentFleetAsync()
    {
        currentState = GameState.WaitingForOpponent;
        ClearGhostPreview();
        ShowDialog("Waiting for opponent to place their fleet...", 0f);

        string url = $"{shipApiUrl}/status/{GameSettings.Instance.activeGameId}";
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        while (this != null && currentState == GameState.WaitingForOpponent)
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var status = JsonSerializer.Deserialize<FleetStatusDto>(json, options);
                    if (status != null)
                    {
                        // Catch forfeits even if the opponent quit before placing ships
                        if (CheckForGameOverFromStatus(status)) return;

                        if (status.BothReady)
                        {
                            ApplyMatchStatusUI(status);
                            await SyncMovesFromApiAsync();
                            if (currentState == GameState.GameOver) return;

                            bool isPlayer1 = string.Equals(
                                GameSettings.Instance.localPlayerId,
                                status.User1Id,
                                StringComparison.OrdinalIgnoreCase);

                            bool isMyTurn = (isPlayer1 && status.User1Turn) || (!isPlayer1 && !status.User1Turn);

                            if (isMyTurn)
                            {
                                currentState = GameState.PlayerTurn;
                                ShowDialog("Both fleets ready! Your turn to fire!", 3f);
                            }
                            else
                            {
                                currentState = GameState.OpponentTurn;
                                ShowDialog("Both fleets ready! Waiting for opponent's move...", 0f);
                                _ = PollOpponentTurnAsync();
                            }
                            return;
                        }
                    }

                    if (status != null && status.BothReady)
                    {
                        await SyncMovesFromApiAsync();
                        if (currentState == GameState.GameOver) return;

                        bool isPlayer1 = string.Equals(
                            GameSettings.Instance.localPlayerId,
                            status.User1Id,
                            StringComparison.OrdinalIgnoreCase);

                        bool isMyTurn = (isPlayer1 && status.User1Turn) || (!isPlayer1 && !status.User1Turn);

                        if (isMyTurn)
                        {
                            currentState = GameState.PlayerTurn;
                            ShowDialog("Both fleets ready! Your turn to fire!", 3f);
                        }
                        else
                        {
                            currentState = GameState.OpponentTurn;
                            ShowDialog("Both fleets ready! Waiting for opponent's move...", 0f);
                            _ = PollOpponentTurnAsync();
                        }
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error checking fleet status: {ex.Message}");
            }

            await Task.Delay(2000);
        }
    }
        private void ApplyMatchStatusUI(FleetStatusDto status)
    {
        if (status == null) return;

        bool isPlayer1 = string.Equals(
            GameSettings.Instance.localPlayerId,
            status.User1Id,
            StringComparison.OrdinalIgnoreCase);

        int myRemaining = isPlayer1 ? status.User1ShipsRemaining : status.User2ShipsRemaining;
        int enemyRemaining = isPlayer1 ? status.User2ShipsRemaining : status.User1ShipsRemaining;
        string enemyName = isPlayer1
            ? (string.IsNullOrEmpty(status.User2Username) ? "Opponent" : status.User2Username)
            : (string.IsNullOrEmpty(status.User1Username) ? "Opponent" : status.User1Username);

        // 1. Update HUD counter if wired in Inspector
        if (fleetStatusText != null)
        {
            fleetStatusText.text = $"Your Fleet: {myRemaining}/5  |  {enemyName}: {enemyRemaining}/5";
        }

        // 2. Announce if the opponent just sunk one of your ships
        var mySunkShips = isPlayer1 ? status.User1SunkShips : status.User2SunkShips;
        if (mySunkShips != null)
        {
            foreach (string shipName in mySunkShips)
            {
                if (announcedMySunkShips.Add(shipName))
                {
                    ShowDialog($"Warning! {enemyName} sunk your {shipName}!", 3f);
                }
            }
        }
    }

    private bool CheckForGameOverFromStatus(FleetStatusDto status)
    {
        if (status == null || !string.Equals(status.GameState, "Completed", StringComparison.OrdinalIgnoreCase))
            return false;

        bool iWon = string.Equals(
            status.WinnerId,
            GameSettings.Instance.localPlayerId,
            StringComparison.OrdinalIgnoreCase);

        string title = iWon ? "VICTORY!" : "DEFEAT!";
        string message = iWon
            ? "You won the battle!"
            : "Your opponent won the battle.";

        TriggerGameOver(title, message);
        return true;
    }

    private void TriggerGameOver(string title, string message)
    {
        currentState = GameState.GameOver;
        ClearGhostPreview();

        if (gameOverPanel != null)
        {
            if (dialogCoroutine != null)
                StopCoroutine(dialogCoroutine);

            if (dialogOverlay != null)
                dialogOverlay.SetActive(false);

            gameOverPanel.SetActive(true);
            if (gameOverTitleText != null) gameOverTitleText.text = title;
            if (gameOverMessageText != null) gameOverMessageText.text = message;
        }
        else
        {
            ShowDialog($"{title} {message}", 0f);
        }
    }

    // Wire this to your Game Over panel's "Return to Lobby" button in the Inspector
    public void ReturnToLobby()
    {
        if (GameSettings.Instance != null)
            GameSettings.Instance.activeGameId = string.Empty;

        SceneManager.LoadScene("GameSelection");
    }
    private void SetSetupUiVisible(bool visible)
    {
        if (fleetSetupPanel != null)
            fleetSetupPanel.SetActive(visible);

        if (lockInFleetButton != null)
        {
            lockInFleetButton.gameObject.SetActive(visible);
            lockInFleetButton.interactable = false;
        }

        if (resetFleetButton != null)
        {
            resetFleetButton.gameObject.SetActive(visible);
            resetFleetButton.interactable = false;
        }
    }

    public void OnResetFleetClicked()
    {
        if (currentState != GameState.Setup) return;

        foreach (GameObject ship in spawnedShipObjects)
        {
            if (ship != null) Destroy(ship);
        }
        spawnedShipObjects.Clear();
        placedShips.Clear();

        playerBoard = new GameBoard();
        currentShipIndex = 0;
        isSetupPhase = true;
        ClearGhostPreview();

        if (lockInFleetButton != null) lockInFleetButton.interactable = false;
        if (resetFleetButton != null) resetFleetButton.interactable = false;

        ShowDialog("Fleet reset! Place your ships.", 2.5f);
    }

    public async void OnLockInFleetClicked()
    {
        if (currentState != GameState.Setup || currentShipIndex < shipLengths.Length) return;

        isSetupPhase = false;
        ClearGhostPreview();
        SetSetupUiVisible(false);

        if (GameSettings.Instance != null && !string.IsNullOrEmpty(GameSettings.Instance.activeGameId))
        {
            await SavePlayerFleetToApi();
        }
        else
        {
            currentState = GameState.PlayerTurn;
            PlaceEnemyShips();
            ShowDialog("Setup Complete! It is your turn to fire!", 3f);
        }
    }
}
[Serializable]
public class MoveDTO
{
    public string Id;
    public string GameId;
    public string AttackUserId; // Or string, depending on your tblUser setup
    public int RowCoord;
    public int ColCoord;
    public bool IsHit;
}
[Serializable]
public class MoveListWrapper
{
    public List<MoveDTO> Items;
}
