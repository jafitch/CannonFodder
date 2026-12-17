using System;
using System.Collections.Generic;

namespace IMJF.CannonFodder.MAUI.Models.Dtos
{
    // =========================================================================
    // CONSTANTS
    // =========================================================================

    public static class GameStates
    {
        public const string Joinable = "Joinable";
        public const string InProgress = "In Progress";
        public const string Completed = "Completed";
    }

    // =========================================================================
    // 1. AUTH (UserController)
    // =========================================================================

    /// <summary>POST /api/User/authenticate</summary>
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>POST /api/User/register (add extra profile fields if required by Swagger)</summary>
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>Response from POST /api/User/login</summary>
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;

    }

    // =========================================================================
    // 2. LOBBY, FORFEIT & HISTORY (GameController)
    // =========================================================================

    /// <summary>POST /api/Game/create</summary>
    public class CreateGameRequest
    {
        public Guid User1Id { get; set; }
    }

    /// <summary>PUT /api/Game/join</summary>
    public class JoinGameRequest
    {
        public Guid GameId { get; set; }
        public Guid User2Id { get; set; }
    }

    /// <summary>PUT /api/Game/forfeit</summary>
    public class ForfeitGameRequest
    {
        public Guid GameId { get; set; }
        public Guid UserId { get; set; }
    }

    /// <summary>Item returned by GET /api/Game/joinable?userId={userId}</summary>
    public class GameLobbyDto
    {
        public Guid Id { get; set; }
        public Guid User1Id { get; set; }
        public string? User1Username { get; set; }
        public Guid? User2Id { get; set; }
        public bool User1Turn { get; set; }
        public Guid? WinnerId { get; set; }
        public string GameState { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public string HostUsername { get; set; } = string.Empty;
    }

    /// <summary>Response from GET /api/Game/history/{userId}</summary>
    public class PlayerHistoryDto
    {
        public Guid UserId { get; set; }
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public double WinRate { get; set; }
        public List<MatchHistoryItemDto> Matches { get; set; } = new();
    }

    public class MatchHistoryItemDto
    {
        public Guid GameId { get; set; }
        public Guid? OpponentId { get; set; }
        public string OpponentUsername { get; set; } = "Unknown";
        public bool Won { get; set; }
        public string Result { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
    }

    // =========================================================================
    // 3. SHIP TYPES, FLEETS & POLLING (ShipTypeController / ShipController)
    // =========================================================================

    /// <summary>Item returned by GET /api/ShipType</summary>
    public class ShipTypeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Size { get; set; }
    }

    /// <summary>Shared coordinate payload (RowCoord = Y: 0-9, ColCoord = X: 0-9)</summary>
    public class CoordinateDto
    {
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
    }

    public class ShipPlacementDto
    {
        public string ShipTypeName { get; set; } = string.Empty;
        public List<CoordinateDto> Coordinates { get; set; } = new();
    }

    /// <summary>POST /api/Ship/place-fleet</summary>
    public class PlaceFleetRequest
    {
        public Guid GameId { get; set; }
        public Guid UserId { get; set; }
        public List<ShipPlacementDto> Ships { get; set; } = new();
    }

    /// <summary>Item returned by GET /api/Ship/fleet/{gameId}/{userId}</summary>
    public class FleetShipDto
    {
        public Guid ShipId { get; set; }
        public Guid ShipTypeId { get; set; }
        public string ShipTypeName { get; set; } = string.Empty;
        public int Size { get; set; }
        public bool IsSunk { get; set; }
        public List<CoordinateDto> Coordinates { get; set; } = new();
    }

    /// <summary>Response from GET /api/Ship/status/{gameId} (primary polling endpoint)</summary>
    public class FleetStatusDto
    {
        public Guid GameId { get; set; }
        public string GameState { get; set; } = string.Empty;
        public Guid? WinnerId { get; set; }
        public bool User1Turn { get; set; }

        public Guid User1Id { get; set; }
        public string User1Username { get; set; } = string.Empty;
        public bool User1Ready { get; set; }
        public int User1ShipsRemaining { get; set; }
        public List<string> User1SunkShips { get; set; } = new();

        public Guid? User2Id { get; set; }
        public string? User2Username { get; set; }
        public bool User2Ready { get; set; }
        public int User2ShipsRemaining { get; set; }
        public List<string> User2SunkShips { get; set; } = new();

        public bool BothReady { get; set; }

        /// <summary>Helper to determine if it is the local player's turn.</summary>
        public bool IsUserTurn(Guid localUserId) =>
            (User1Id == localUserId && User1Turn) ||
            (User2Id == localUserId && !User1Turn);
    }

    // =========================================================================
    // 4. COMBAT & MOVE HISTORY (MoveController)
    // =========================================================================

    /// <summary>POST /api/Move/fire</summary>
    public class FireShotRequest
    {
        public Guid GameId { get; set; }
        public Guid AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
    }

    /// <summary>Response from POST /api/Move/fire</summary>
    public class FireResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
        public string Result { get; set; } = string.Empty;
        public bool IsSunk { get; set; }
        public string? SunkShipName { get; set; }
        public bool IsGameOver { get; set; }
        public Guid? WinnerId { get; set; }
        public bool User1Turn { get; set; }
    }

    /// <summary>Item returned by GET /api/Move/game/{gameId}</summary>
    public class GameMoveDto
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public Guid AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public string Result { get; set; } = string.Empty;
        public bool IsHit { get; set; }
    }
}
