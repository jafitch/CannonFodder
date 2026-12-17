
using IMJF.CannonFodder.MAUI.Models.Dtos;
using IMJF.CannonFodder.MAUI.Services;

namespace IMJF.CannonFodder.MAUI;

public partial class GameLobbyPage : ContentPage
{
    private readonly GameApiService gameApiService;

    public GameLobbyPage()
    {
        InitializeComponent();
        gameApiService = new GameApiService();
    }

    private async void CreateGameButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Get the logged-in player's ID
            string savedUserId = Preferences.Get("UserId", "");

            if (!Guid.TryParse(savedUserId, out Guid userId))
            {
                await DisplayAlert("Error",
                    "Unable to find your user account. Please log in again.",
                    "OK");
                return;
            }

            CreateGameRequest request = new CreateGameRequest
            {
                User1Id = userId
            };

            // Send the request to the API
            GameLobbyDto? game =
                await gameApiService.CreateGameAsync(request);

            if (game == null)
            {
                await DisplayAlert("Error",
                    "The game could not be created.",
                    "OK");
                return;
            }

            await DisplayAlert(
                "Game Created",
                "Your game was created successfully! Now place your fleet.",
                "OK");

            await Navigation.PushAsync(new GameboardPage(game.Id, false));

        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }


    private async void RefreshGamesButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            string savedUserId = Preferences.Get("UserId", "");

            if (!Guid.TryParse(savedUserId, out Guid userId))
            {
                await DisplayAlert("Error", "Please log in again.", "OK");
                return;
            }

            List<GameLobbyDto>? games =
                await gameApiService.GetJoinableGamesAsync(userId);

            AvailableGamesLayout.Children.Clear();

            if (games == null || games.Count == 0)
            {
                AvailableGamesLayout.Children.Add(new Label
                {
                    Text = "No available games found.",
                    TextColor = Color.FromArgb("#49351F"),
                    HorizontalOptions = LayoutOptions.Center
                });

                return;
            }

            foreach (GameLobbyDto game in games)
            {
                Border gameBorder = new Border
                {
                    BackgroundColor = Color.FromArgb("#F2D9A5"),
                    Stroke = Color.FromArgb("#49351F"),
                    StrokeThickness = 2,
                    Padding = 15,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                    {
                        CornerRadius = 12
                    }
                };

                VerticalStackLayout layout = new VerticalStackLayout
                {
                    Spacing = 8
                };

                layout.Children.Add(new Label
                {
                    Text = $"Host: {game.HostUsername}",
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 18,
                    TextColor = Color.FromArgb("#21170D")
                });

                layout.Children.Add(new Label
                {
                    Text = $"Status: {game.GameState}",
                    TextColor = Color.FromArgb("#49351F")
                });

                Button joinButton = new Button
                {
                    Text = "JOIN GAME",
                    BackgroundColor = Color.FromArgb("#8b572a"),
                    TextColor = Colors.White,
                    FontAttributes = FontAttributes.Bold
                };

                joinButton.Text = game.GameState == "In Progress"
                    ? "REJOIN GAME"
                    : "JOIN GAME";

                joinButton.Clicked += async (sender, e) =>
                {
                    if (game.GameState == "In Progress")
                    {
                        await Navigation.PushAsync(new AttackPage(game.Id, false));
                    }
                    else
                    {
                        await JoinGameAsync(game.Id);
                    }
                };

                layout.Children.Add(joinButton);

                gameBorder.Content = layout;

                AvailableGamesLayout.Children.Add(gameBorder);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async Task JoinGameAsync(Guid gameId)
    {
        try
        {
            string savedUserId = Preferences.Get("UserId", "");

            if (!Guid.TryParse(savedUserId, out Guid userId))
            {
                await DisplayAlert("Error", "Please log in again.", "OK");
                return;
            }

            JoinGameRequest request = new JoinGameRequest
            {
                GameId = gameId,
                User2Id = userId
            };

            GameLobbyDto? game =
                await gameApiService.JoinGameAsync(request);

            if (game == null)
            {
                await DisplayAlert("Error", "Unable to join this game.", "OK");
                return;
            }

            await DisplayAlert(
                "Game Joined",
                "You successfully joined the game!",
                "OK");

            await Navigation.PushAsync(new GameboardPage(game.Id, false));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Join Error", ex.Message, "OK");
        }
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
