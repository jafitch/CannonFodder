using Microsoft.AspNetCore.SignalR.Client;
namespace IMJF.Utility
{
    public abstract class SignalRConnection
    {
        private string hubAddress = string.Empty;
        private HubConnection? hubConnection;
        private string owner = string.Empty;
        public string? User { get; set; }
        public string? Message { get; set; }
        public SignalRConnection(string hubAddress)
        {
            this.hubAddress = hubAddress;

        }
        public SignalRConnection(string hubAddress, string owner)
        {
            this.hubAddress = hubAddress;
            this.owner = owner;
        }
        public HubConnection? HubConnection
        {
            get { return hubConnection; }
        }
        public void Start()
        {
            hubConnection = new HubConnectionBuilder()
                .WithUrl(hubAddress)
                .Build();
            //Designate what to do when this gets a message
            hubConnection.On<string, string>("ReceiveMessage", (s1, s2) => OnSend(s1, s2));
            hubConnection.StartAsync();
        }
        public void ConnectToChannel(string user)
        {
            try
            {
                Start();
                string message = user + " connected...";
                hubConnection?.InvokeAsync("SendMessage", "System", message);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void SendMessageToChannel(string user, string message)
        {
            try
            {
                hubConnection?.InvokeAsync("SendMessage", user, message);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void Stop()
        {
            hubConnection?.StopAsync();
        }
        public abstract void OnSend(string user, string message);
    }
}
