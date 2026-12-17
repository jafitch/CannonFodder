namespace IMJF.CannonFodder.BL.Models
{
    /// <summary>
    /// DTO for Game report export
    /// </summary>
    public class GameReport
    {
        public string HostUsername { get; set; } = string.Empty;
        public string OpponentUsername { get; set; } = string.Empty;
        public string GameState { get; set; } = string.Empty;
        public string WinnerUsername { get; set; } = string.Empty;
        public string StartedAt { get; set; } = string.Empty;
        public string EndedAt { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for User report export
    /// </summary>
    public class UserReport
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for Ship report export
    /// </summary>
    public class ShipReport
    {
        public string Id { get; set; } = string.Empty;
        public string ShipTypeName { get; set; } = string.Empty;
        public string GameId { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public string IsSunk { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for Move report export
    /// </summary>
    public class MoveReport
    {
        public string Id { get; set; } = string.Empty;
        public string GameId { get; set; } = string.Empty;
        public string AttackUserId { get; set; } = string.Empty;
        public string RowCoord { get; set; } = string.Empty;
        public string ColCoord { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for ShipCoordinate report export
    /// </summary>
    public class ShipCoordinateReport
    {
        public string Id { get; set; } = string.Empty;
        public string ShipId { get; set; } = string.Empty;
        public string RowCoord { get; set; } = string.Empty;
        public string ColCoord { get; set; } = string.Empty;
        public string IsHit { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for ShipType report export
    /// </summary>
    public class ShipTypeReport
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
    }
}
