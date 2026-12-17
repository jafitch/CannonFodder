using System;
using System.Collections.Generic;
using System.Text;

namespace IMJF.CannonFodder.PL.Entities
{
    public partial class tblShip:IEntity
    {
        public Guid Id { get; set; }
        public Guid ShipTypeId { get; set; }
        public bool IsSunk { get; set; }
        public Guid UserId { get; set; }
        public Guid GameId { get; set; }
        public virtual tblShipType ShipType { get; set; } = null!;
        public virtual tblUser User { get; set; } = null!;
        public virtual tblGame Game { get; set; } = null!;
    }
}
