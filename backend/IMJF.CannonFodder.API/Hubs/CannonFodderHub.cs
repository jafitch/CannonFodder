using Microsoft.AspNetCore.SignalR;
namespace IMJF.CannonFodder.API.Hubs
{
    public class CannonFodderHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            //Optional BL Calls
            //Send the Message to all connected clients
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
        public async Task JoinGame(string gameId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
            await Clients.Group(gameId).SendAsync("PlayerJoined");
        }

        // Updated to rowCoord and colCoord
        public async Task FireAttack(string gameId, int rowCoord, int colCoord)
        {
            await Clients.OthersInGroup(gameId).SendAsync("ReceiveAttack", rowCoord, colCoord);
        }

        // Updated to rowCoord and colCoord
        public async Task SendAttackResult(string gameId, int rowCoord, int colCoord, bool isHit)
        {
            await Clients.OthersInGroup(gameId).SendAsync("AttackResult", rowCoord, colCoord, isHit);
        }

    }
}
