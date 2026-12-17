using System;
using System.Collections.Generic;
using System.Text;

namespace IMJF.CannonFodder.PL.Entities
{
    public partial class tblUser:IEntity
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
