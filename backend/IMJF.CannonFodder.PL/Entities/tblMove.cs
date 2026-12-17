using System;
using System.Collections.Generic;
using System.Text;

namespace IMJF.CannonFodder.PL.Entities
{
    public partial class tblMove:IEntity
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public Guid AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        public string Result { get; set; } = null!;
        public virtual tblGame Game { get; set; } = null!;
        public virtual tblUser AttackUser { get; set; } = null!;
    }
}
