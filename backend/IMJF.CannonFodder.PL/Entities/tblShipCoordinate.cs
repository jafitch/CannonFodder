using System;
using System.Collections.Generic;
using System.Text;

namespace IMJF.CannonFodder.PL.Entities
{
    public partial class tblShipCoordinate:IEntity
    {
        public Guid Id { get; set; }
        public Guid ShipId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public bool IsHit { get; set; }
        public virtual tblShip Ship { get; set; } = null!;
    }
}
