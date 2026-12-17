namespace IMJF.CannonFodder.BL.Models
{
    public class ShipCoordinate
    {
        public Guid Id { get; set; }
        public Guid ShipId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }

    }
}
