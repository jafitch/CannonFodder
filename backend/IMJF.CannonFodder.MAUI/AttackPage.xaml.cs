using IMJF.CannonFodder.MAUI.Models.Dtos;
using IMJF.CannonFodder.MAUI.Services;
using Grid = Microsoft.Maui.Controls.Grid;
namespace IMJF.CannonFodder.MAUI;
using Microsoft.Maui.Storage;
using Plugin.Maui.Audio;
using IMJF.CannonFodder.MAUI.Services;


public partial class AttackPage : ContentPage
{
    private Guid gameId;
    private readonly GameApiService api = new GameApiService();
    private bool isComputerGame;
    private readonly SoundService soundService;
    private int selectedRow = 3;
    private int selectedColumn = 4;

    private Border selectedCell;

    private Border[,] targetCells = new Border[10, 10];
    private Border[,] defensiveCells = new Border[10, 10];
    private Image[,] targetMarkers = new Image[10, 10];
    private Image[,] defensiveMarkers = new Image[10, 10];

    private readonly GameHubService hub = new GameHubService();
    private readonly string[] columns =
    {
        "A", "B", "C", "D", "E",
        "F", "G", "H", "I", "J"
    };

    public AttackPage(Guid gameId, bool isComputerGame)
    {
        InitializeComponent();

        this.gameId = gameId;
        this.isComputerGame = isComputerGame;
        soundService = new SoundService(AudioManager.Current);

        CreateTargetGrid();
        CreateDefensiveGrid();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await hub.ConnectAsync();
            await hub.JoinGameAsync(gameId);

            hub.OnAttackReceived((row, col) =>
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await LoadPreviousMovesAsync();
                    await RefreshTurnIndicatorAsync();
                });
            });

            hub.OnAttackResultReceived((row, col, isHit) =>
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await LoadPreviousMovesAsync();
                    await RefreshTurnIndicatorAsync();
                });
            });

            await LoadPlayerFleetAsync();
            await LoadPreviousMovesAsync();
            await RefreshTurnIndicatorAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Connection Error", ex.Message, "OK");
        }
    }

    //private async Task CheckGameTypeAsync()
    //{
    //    Guid userId = Guid.Parse(Preferences.Get("UserId", ""));

    //    var games = await api.GetJoinableGamesAsync(userId);

    //    var currentGame = games?.FirstOrDefault(g => g.Id == gameId);

    //    isComputerGame = currentGame?.User2Id ==
    //                     IMJF.CannonFodder.BL.Models.GameConstants.ComputerUserId;

    //}

    private void CreateTargetGrid()
    {
        TargetGrid.ColumnDefinitions.Clear();
        TargetGrid.RowDefinitions.Clear();

        TargetGrid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = 50 });

        for (int i = 0; i < 10; i++)
        {
            TargetGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = 55 });
        }

        TargetGrid.RowDefinitions.Add(
            new RowDefinition { Height = 50 });

        for (int i = 0; i < 10; i++)
        {
            TargetGrid.RowDefinitions.Add(
                new RowDefinition { Height = 55 });
        }

        // Column Labels
        for (int col = 0; col < 10; col++)
        {
            Label letter = new Label
            {
                Text = columns[col],
                FontSize = 32,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "Georgia",
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            TargetGrid.Add(letter, col + 1, 0);
        }

        // Create Cells
        for (int row = 0; row < 10; row++)
        {
            Label number = new Label
            {
                Text = (row + 1).ToString(),
                FontSize = 32,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "Georgia",
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            TargetGrid.Add(number, 0, row + 1);

            for (int col = 0; col < 10; col++)
            {
                Grid cellContent = new Grid();

                Image marker = new Image
                {
                    Aspect = Aspect.AspectFit,
                    Margin = 3,
                    IsVisible = false
                };

                cellContent.Children.Add(marker);

                targetMarkers[row, col] = marker;

                Border cell = new Border
                {
                    Stroke = Color.FromArgb("#BFFFFFFF"),
                    StrokeThickness = 0.8,
                    BackgroundColor = Color.FromArgb("#55305D78"),
                    Padding = 0,
                    Content = cellContent
                };

                int currentRow = row;
                int currentCol = col;

                var tap = new TapGestureRecognizer();

                tap.Command = new Command(() =>
                {
                    SelectCell(currentRow, currentCol);
                });

                cell.GestureRecognizers.Add(tap);

                TargetGrid.Add(cell, col + 1, row + 1);

                targetCells[row, col] = cell;

                if (row == selectedRow && col == selectedColumn)
                {
                    selectedCell = cell;
                    cell.Stroke = Colors.Black;
                    cell.StrokeThickness = 2;
                }
            }
        }

        UpdateCoordinate();
    }


    private void CreateDefensiveGrid()
    {
        DefensiveGrid.Children.Clear();
        DefensiveGrid.ColumnDefinitions.Clear();
        DefensiveGrid.RowDefinitions.Clear();

        DefensiveShipGrid.Children.Clear();
        DefensiveShipGrid.ColumnDefinitions.Clear();
        DefensiveShipGrid.RowDefinitions.Clear();

        DefensiveGrid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = 50 });

        for (int i = 0; i < 10; i++)
        {
            DefensiveGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = 55 });
        }

        DefensiveGrid.RowDefinitions.Add(
            new RowDefinition { Height = 50 });

        for (int i = 0; i < 10; i++)
        {
            DefensiveGrid.RowDefinitions.Add(
                new RowDefinition { Height = 55 });
        }

        // Match ship image layer to defensive grid
        DefensiveShipGrid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = 50 });

        for (int i = 0; i < 10; i++)
        {
            DefensiveShipGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = 55 });
        }

        DefensiveShipGrid.RowDefinitions.Add(
            new RowDefinition { Height = 50 });

        for (int i = 0; i < 10; i++)
        {
            DefensiveShipGrid.RowDefinitions.Add(
                new RowDefinition { Height = 55 });
        }

        // Column Labels
        for (int col = 0; col < 10; col++)
        {
            Label letter = new Label
            {
                Text = columns[col],
                FontSize = 32,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "Georgia",
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            DefensiveGrid.Add(letter, col + 1, 0);
        }

        // Create Cells
        for (int row = 0; row < 10; row++)
        {
            Label number = new Label
            {
                Text = (row + 1).ToString(),
                FontSize = 32,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "Georgia",
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            DefensiveGrid.Add(number, 0, row + 1);

            for (int col = 0; col < 10; col++)
            {
                Grid cellContent = new Grid();

                Image marker = new Image
                {
                    Aspect = Aspect.Fill,
                    Margin = 3,
                    IsVisible = false
                };

                cellContent.Children.Add(marker);

                defensiveMarkers[row, col] = marker;

                Border cell = new Border
                {
                    Stroke = Color.FromArgb("#BFFFFFFF"),
                    StrokeThickness = 0.8,
                    BackgroundColor = Colors.Transparent,
                    Padding = 0,
                    Content = cellContent
                };

                DefensiveGrid.Add(cell, col + 1, row + 1);

                defensiveCells[row, col] = cell;
            }
        }
    }


    private bool ContainsPosition(int[,] positions, int row, int col)
    {
        for (int i = 0; i < positions.GetLength(0); i++)
        {
            if (positions[i, 0] == row &&
                positions[i, 1] == col)
            {
                return true;
            }
        }

        return false;
    }

    private void SelectCell(int row, int col)
    {
        // Remove highlighting from previously selected cell
        if (selectedCell != null)
        {
            selectedCell.Stroke = Color.FromArgb("#CBD5E1");
            selectedCell.StrokeThickness = 0.6;
        }

        // Update selected coordinates
        selectedRow = row;
        selectedColumn = col;

        // Get the newly selected cell directly
        selectedCell = targetCells[row, col];

        // Highlight selected cell
        selectedCell.Stroke = Colors.Black;
        selectedCell.StrokeThickness = 2;

        // Update coordinate display
        UpdateCoordinate();
    }

    private void UpdateCoordinate()
    {
        CoordinateLabel.Text =
            $"{columns[selectedColumn]}{selectedRow + 1}";
    }

    private void CoordinateEntry_Completed(
        object sender, EventArgs e)
    {
        string coordinate = CoordinateEntry.Text?.Trim().ToUpper();

        if (string.IsNullOrEmpty(coordinate) || coordinate.Length < 2)
            return;

        int col = Array.IndexOf(columns, coordinate.Substring(0, 1));

        if (col < 0 ||
            !int.TryParse(coordinate.Substring(1), out int row) ||
            row < 1 || row > 10)
        {
            DisplayAlert("Invalid Coordinate",
                "Enter a coordinate between A1 and J10.", "OK");

            return;
        }

        SelectCell(row - 1, col);
        CoordinateEntry.Text = "";
    }



    private async void FireButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            Guid userId = Guid.Parse(Preferences.Get("UserId", ""));

            //await soundService.PlaySoundAsync("cannon_fire.wav");

            FireShotRequest request = new FireShotRequest
            {
                GameId = gameId,
                AttackUserId = userId,
                RowCoord = selectedRow,
                ColCoord = selectedColumn
            };

            // Player takes their turn.
            FireResultDto? result = await api.FireShotAsync(request);


            if (result == null || !result.Success)
            {
                await DisplayAlert("Error", result?.Message ?? "No response received.", "OK");
                return;
            }

            //UpdateTurnIndicator(result.User1Turn);
            await RefreshTurnIndicatorAsync();

            if (result.IsSunk)
            {
                await DisplayAlert(
                    "Ship Sunk!",
                    $"You sunk the enemy {result.SunkShipName}!",
                    "Awesome!");
            }
            else if (result.IsHit)
            {
                await soundService.PlaySoundAsync("impact.wav");
            }
            else
            {
                await soundService.PlaySoundAsync("splash.wav");
            }

            await LoadPreviousMovesAsync();

            if (result.IsGameOver)
            {
                await DisplayAlert("Game Over", result.Message, "OK");
                return;
            }

            // Let the computer take its turn.
            if (isComputerGame)
            {
                FireResultDto? computerResult = await api.ComputerTurnAsync(gameId);

                if (computerResult == null || !computerResult.Success)
                {
                    await DisplayAlert(
                        "Computer Error",
                        computerResult?.Message ?? "Computer did not respond.",
                        "OK");
                    return;
                }

                //UpdateTurnIndicator(computerResult.User1Turn);
                await RefreshTurnIndicatorAsync();

                if (computerResult.IsSunk)
                {
                    await DisplayAlert(
                        "Your Ship Was Sunk!",
                        $"The computer sunk your {computerResult.SunkShipName}!",
                        "OK");
                }

                await LoadPreviousMovesAsync();

                if (computerResult.IsGameOver)
                {
                    await DisplayAlert(
                        "Game Over",
                        computerResult.Message,
                        "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Attack Error", ex.Message, "OK");
        }
    }


    private void UpdateTurnIndicator(bool user1Turn)
    {
        if (user1Turn)
        {
            lblTurnIndicator.Text = "Player 1 Turn";
            lblTurnIndicator.TextColor = Colors.Green;
        }
        else
        {
            lblTurnIndicator.Text = "Player 2 Turn";
            lblTurnIndicator.TextColor = Colors.Blue;
        }
    }

    private async Task RefreshTurnIndicatorAsync()
    {
        try
        {
            var status = await api.GetFleetStatusAsync(gameId);

            if (status != null)
            {
                UpdateTurnIndicator(status.User1Turn);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Turn indicator error: {ex.Message}");
        }
    }

    private async Task LoadPreviousMovesAsync()
    {
        var moves = await api.GetGameMovesAsync(gameId);

        Guid userId = Guid.Parse(Preferences.Get("UserId", ""));

        foreach (var move in moves)
        {
            bool isHit = move.Result == "Hit";

            string imageName = isHit
                ? "hit_marker.png"
                : "splash_marker.png";

            if (move.AttackUserId == userId)
            {
                targetMarkers[move.RowCoord, move.ColCoord].Source = imageName;
                targetMarkers[move.RowCoord, move.ColCoord].IsVisible = true;
            }
            else
            {
                defensiveMarkers[move.RowCoord, move.ColCoord].Source = imageName;
                defensiveMarkers[move.RowCoord, move.ColCoord].IsVisible = true;
            }
        }
    }

    private async Task LoadPlayerFleetAsync()
    {
        try
        {
            Guid userId = Guid.Parse(Preferences.Get("UserId", ""));

            var ships = await api.GetPlayerFleetAsync(gameId, userId);
            DisplayPlayerShips(ships);

            foreach (var ship in ships)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ship: {ship.ShipTypeName}, Size: {ship.Size}, " +
                    $"Coordinates: {string.Join(", ", ship.Coordinates.Select(c => $"({c.RowCoord},{c.ColCoord})"))}");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fleet Error", ex.Message, "OK");
        }
    }


    private void DisplayPlayerShips(List<FleetShipDto> ships)
    {
        DefensiveShipGrid.Children.Clear();

        foreach (var ship in ships)
        {
            if (ship.Coordinates == null || ship.Coordinates.Count == 0)
                continue;

            int minRow = ship.Coordinates.Min(c => c.RowCoord);
            int minCol = ship.Coordinates.Min(c => c.ColCoord);

            bool horizontal = ship.Coordinates.Min(c => c.RowCoord) ==
                              ship.Coordinates.Max(c => c.RowCoord);

            string imageName = GetShipImageName(ship.ShipTypeName);

            if (string.IsNullOrEmpty(imageName))
                continue;

            // Create the ship image
            Image shipImage = new Image
            {
                Source = imageName,
                Aspect = Aspect.Fill,
                Opacity = 1.0
            };

            // Create a container for the entire ship
            Grid shipContainer = new Grid();

            shipContainer.Children.Add(shipImage);

            int gridRow = minRow + 1;
            int gridColumn = minCol + 1;

            DefensiveShipGrid.Add(shipContainer, gridColumn, gridRow);

            if (horizontal)
            {
                // Occupy all horizontal coordinates
                Grid.SetColumnSpan(shipContainer, ship.Size);

                shipImage.HorizontalOptions = LayoutOptions.Fill;
                shipImage.VerticalOptions = LayoutOptions.Fill;
            }
            else
            {
                // Occupy all vertical coordinates
                Grid.SetRowSpan(shipContainer, ship.Size);

                // Rotate the image inside its vertical container
                shipImage.WidthRequest = ship.Size * 62;
                shipImage.HeightRequest = 62;
                shipImage.HorizontalOptions = LayoutOptions.Center;
                shipImage.VerticalOptions = LayoutOptions.Center;
                shipImage.Rotation = 90;
            }
        }
    }

    private string GetShipImageName(string shipTypeName)
    {
        return shipTypeName switch
        {
            "Iron Maiden" => "ship_battleship.png",
            "Dread Kraken" => "ship_carrier.png",
            "Cutlass" => "ship_destroyer.png",
            "Sea Serpent" => "ship_cruiser.png",
            "Reaper" => "ship_submarine.png",
            _ => string.Empty
        };
    }


    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        while (Navigation.NavigationStack.Count > 1 &&
               Navigation.NavigationStack[^1] is not GameLobbyPage)
        {
            await Navigation.PopAsync(false);
        }
    }


    private async void ForfeitButton_Clicked(object sender, EventArgs e)
{
    bool confirm = await DisplayAlert(
        "Forfeit Game",
        "Are you sure you want to forfeit this game? This cannot be undone.",
        "Forfeit",
        "Cancel");

    if (!confirm)
        return;

    try
    {
        if (!Guid.TryParse(
            Preferences.Get("UserId", ""),
            out Guid userId))
        {
            await DisplayAlert("Error", "Unable to identify your user account.", "OK");
            return;
        }

        ForfeitGameRequest request = new ForfeitGameRequest
        {
            GameId = gameId,
            UserId = userId
        };

        await api.ForfeitGameAsync(request);

        await DisplayAlert(
            "Game Forfeited",
            "The game has been forfeited.",
            "OK");

        await Navigation.PopToRootAsync();
    }
    catch (Exception ex)
    {
        await DisplayAlert("Forfeit Error", ex.Message, "OK");
    }
}

}
