namespace IMJF.CannonFodder.BL.Models
{
    public class Game
    {
        public Guid Id { get; set; }
        public Guid User1Id { get; set; }
        public Guid? User2Id { get; set; }
        public bool User1Turn { get; set; }
        public Guid? WinnerId { get; set; }
        public string GameState { get; set; } = null!;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public string HostUsername { get; set; } = null!;

    }
    public class MatchHistoryItemDto
    {
        public Guid GameId { get; set; }
        public Guid? OpponentId { get; set; }
        public string OpponentUsername { get; set; } = "Unknown";
        public bool Won { get; set; }
        public string Result => Won ? "Win" : "Loss";
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
    }

    public class PlayerHistoryDto
    {
        public Guid UserId { get; set; }
        public int TotalGames { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public double WinRate { get; set; }
        public List<MatchHistoryItemDto> Matches { get; set; } = new();
    }
}
