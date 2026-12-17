using System;
using System.Collections.Generic;
using System.Text;

namespace IMJF.CannonFodder.BL
{
    public class GameStateManager
    {
        public Guid GameId { get; set; }
        public string Player1Id { get; set; } = null!;
        public string Player2Id { get; set; } = null!;
        public bool IsPlayer1Turn { get; set; }

        // These will be JSON strings containing your 10x10 arrays
        public string Player1BoardState { get; set; } = null!;  
        public string Player2BoardState { get; set; } = null!;
    }
}
