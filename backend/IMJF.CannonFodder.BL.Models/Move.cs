namespace IMJF.CannonFodder.BL.Models
{
    public class Move
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public Guid AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public string Result { get; set; } = null!;

    }
    public class FireResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
        public string Result { get; set; } = string.Empty; // "Hit" or "Miss"
        public bool IsSunk { get; set; }
        public string? SunkShipName { get; set; }
        public bool IsGameOver { get; set; }
        public Guid? WinnerId { get; set; }
        public bool User1Turn { get; set; }
    }

    public class GameMoveDto
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public Guid AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public string Result { get; set; } = string.Empty;
        public bool IsHit => Result.Equals("Hit", StringComparison.OrdinalIgnoreCase);
    }
}
