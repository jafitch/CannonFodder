using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace IMJF.CannonFodder.PL.Entities
{
    public partial class tblGame: IEntity
    {
        public Guid Id { get; set; }
        public Guid User1Id { get; set; }
        public Guid? User2Id { get; set; }
        public bool User1Turn { get; set; }
        public Guid? WinnerId { get; set; }
        public string GameState { get; set; }=null!;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; } 
        public virtual tblUser User1 { get; set; } = null!;
        public virtual tblUser? User2 { get; set; } = null!;
        public virtual tblUser? Winner { get; set; } = null!;
    }
}
