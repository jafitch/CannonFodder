using Microsoft.AspNetCore.SignalR.Client;

namespace IMJF.CannonFodder.MAUI.Services
{
    public class GameHubService
    {
        private HubConnection connection;

        private const string HubUrl =
            "https://localhost:7175/cannonfodderhub";

        public async Task ConnectAsync()
        {
            if (connection == null)
            {
                connection = new HubConnectionBuilder()
                    .WithUrl(HubUrl)
                    .WithAutomaticReconnect()
                    .Build();
            }

            if (connection.State == HubConnectionState.Disconnected)
            {
                await connection.StartAsync();
            }
        }

        public async Task JoinGameAsync(Guid gameId)
        {
            if (connection?.State == HubConnectionState.Connected)
            {
                await connection.InvokeAsync(
                    "JoinGame",
                    gameId.ToString());
            }
        }

        public void OnAttackReceived(
            Action<int, int> callback)
        {
            connection?.On<int, int>(
                "ReceiveAttack",
                callback);
        }

        public void OnAttackResultReceived(
            Action<int, int, bool> callback)
        {
            connection?.On<int, int, bool>(
                "AttackResult",
                callback);
        }

        public async Task DisconnectAsync()
        {
            if (connection != null)
            {
                await connection.StopAsync();
            }
        }
    }
}
