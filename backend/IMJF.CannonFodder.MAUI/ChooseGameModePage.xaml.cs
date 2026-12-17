
using IMJF.CannonFodder.MAUI.Models.Dtos;
using IMJF.CannonFodder.MAUI.Services;

namespace IMJF.CannonFodder.MAUI;

public partial class GameModePage : ContentPage
{
    private string selectedGameMode = "";

    public GameModePage()
    {
        InitializeComponent();
    }

    private void PlayerOption_Tapped(object sender, TappedEventArgs e)
    {
        selectedGameMode = "Player vs Player";

        PlayerOption.BackgroundColor = Color.FromArgb("#A87537");
        ComputerOption.BackgroundColor = Color.FromArgb("#F2D9A5");
    }

    private void ComputerOption_Tapped(object sender, TappedEventArgs e)
    {
        selectedGameMode = "Player vs Computer";

        ComputerOption.BackgroundColor = Color.FromArgb("#A87537");
        PlayerOption.BackgroundColor = Color.FromArgb("#F2D9A5");
    }

    private async void ContinueButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(selectedGameMode))
        {
            await DisplayAlert("Select Game Mode",
                "Please select a game mode first.", "OK");
            return;
        }

        if (selectedGameMode == "Player vs Player")
        {
            await Navigation.PushAsync(new GameLobbyPage());
        }
        else
        {
            Guid userId = Guid.Parse(Preferences.Get("UserId", ""));

            GameApiService api = new GameApiService();

            var game = await api.CreateComputerGameAsync(
                new CreateGameRequest
                {
                    User1Id = userId
                });

            if (game == null)
            {
                await DisplayAlert("Error", "Could not create computer game.", "OK");
                return;
            }

            var fleetStatus = await api.GetFleetStatusAsync(game.Id);

            if (fleetStatus == null)
            {
                await DisplayAlert("Error", "Could not retrieve fleet status.", "OK");
                return;
            }

            if (fleetStatus.User1Ready && fleetStatus.User2Ready)
            {
                await Navigation.PushAsync(
                    new AttackPage(game.Id, true));
            }
            else
            {
                await Navigation.PushAsync(
                    new GameboardPage(game.Id, true));
            }
        }
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
