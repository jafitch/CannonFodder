namespace IMJF.CannonFodder.BL.Models
{
    public class Ship
    {
        public Guid Id { get; set; }
        public Guid ShipTypeId { get; set; }
        public bool IsSunk { get; set; }
        public Guid UserId { get; set; }
        public Guid GameId { get; set; }

    }
    public class CoordinateDto
    {
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
    }

    public class ShipPlacementDto
    {
        public Guid ShipTypeId { get; set; }
        public string? ShipTypeName { get; set; } // Optional fallback if Unity sends name instead of Guid
        public List<CoordinateDto> Coordinates { get; set; } = new();
    }

    public class FleetShipDto
    {
        public Guid ShipId { get; set; }
        public Guid ShipTypeId { get; set; }
        public string ShipTypeName { get; set; } = string.Empty;
        public int Size { get; set; }
        public bool IsSunk { get; set; }
        public List<CoordinateDto> Coordinates { get; set; } = new();
    }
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

        public bool BothReady => User1Ready && User2Ready;
    }
}
