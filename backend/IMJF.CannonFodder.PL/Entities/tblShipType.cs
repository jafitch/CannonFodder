using System;
using System.Collections.Generic;
using System.Text;

namespace IMJF.CannonFodder.PL.Entities
{
    public partial class tblShipType:IEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Size { get; set; }
    }
}
