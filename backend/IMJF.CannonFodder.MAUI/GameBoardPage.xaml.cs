using IMJF.CannonFodder.MAUI.Models.Dtos;
using IMJF.CannonFodder.MAUI.Services;
using IMJF.CannonFodder.MAUI.Services;

namespace IMJF.CannonFodder.MAUI;

public partial class GameboardPage : ContentPage
{
    private readonly GameApiService api = new GameApiService();
    private List<ShipTypeDto> shipTypes = new();
    private bool isComputerGame;
    private bool shipTypesLoaded = false;
    private List<ShipPlacementDto> placedShips = new();

    private Border[,] boardCells = new Border[10, 10];

    private Guid gameId;
    private int totalShipCount;
    private int? previewRow;
    private int? previewCol;
    private bool ignorePreviewUntilMouseExit = false;

    public GameboardPage(Guid gameId, bool isComputerGame)
    {
        InitializeComponent();

        this.gameId = gameId;
        this.isComputerGame = isComputerGame;

        OrientationPicker.ItemsSource = new List<string>
    {
        "Horizontal",
        "Vertical"
    };

        OrientationPicker.SelectedIndex = 0;
        CreateGameBoard();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (shipTypesLoaded)
            return;

        shipTypes = await api.GetShipTypesAsync();

        ShipPicker.ItemsSource = shipTypes;

        shipTypesLoaded = true;

        totalShipCount = shipTypes.Count;

        UpdateFleetStatus();
    }

    private void CreateGameBoard()
    {
        string[] columns =
        {
        "A", "B", "C", "D", "E",
        "F", "G", "H", "I", "J"
    };


        GameBoardGrid.Children.Clear();
        GameBoardGrid.ColumnDefinitions.Clear();
        GameBoardGrid.RowDefinitions.Clear();

        PlacementShipGrid.Children.Clear();
        PlacementShipGrid.ColumnDefinitions.Clear();
        PlacementShipGrid.RowDefinitions.Clear();

        // Board dimensions: same as AttackPage
        GameBoardGrid.WidthRequest = 700;
        GameBoardGrid.HeightRequest = 700;

        GameBoardGrid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = 55 });

        for (int i = 0; i < 10; i++)
        {
            GameBoardGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = 62 });
        }

        GameBoardGrid.RowDefinitions.Add(
            new RowDefinition { Height = 55 });

        for (int i = 0; i < 10; i++)
        {
            GameBoardGrid.RowDefinitions.Add(
                new RowDefinition { Height = 62 });
        }

        // Match the ship artwork layer to the board
        PlacementShipGrid.ColumnDefinitions.Clear();
        PlacementShipGrid.RowDefinitions.Clear();

        PlacementShipGrid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = 55 });

        for (int i = 0; i < 10; i++)
        {
            PlacementShipGrid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = 62 });
        }

        PlacementShipGrid.RowDefinitions.Add(
            new RowDefinition { Height = 55 });

        for (int i = 0; i < 10; i++)
        {
            PlacementShipGrid.RowDefinitions.Add(
                new RowDefinition { Height = 62 });
        }


        // Column letters
        for (int col = 0; col < 10; col++)
        {
            Label letter = new Label
            {
                Text = columns[col],
                FontSize = 36,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "Georgia",
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            GameBoardGrid.Add(letter, col + 1, 0);
        }

        // Board cells
        for (int row = 0; row < 10; row++)
        {
            Label number = new Label
            {
                Text = (row + 1).ToString(),
                FontSize = 36,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "Georgia",
                TextColor = Colors.Black,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            GameBoardGrid.Add(number, 0, row + 1);

            for (int col = 0; col < 10; col++)
            {
                Label cellContent = new Label
                {
                    Text = "",
                    FontSize = 12,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center
                };

                Border cell = new Border
                {
                    Stroke = Color.FromArgb("#BFFFFFFF"),
                    StrokeThickness = 0.8,
                    BackgroundColor = Color.FromArgb("#55305D78"),
                    Padding = 0,
                    Content = cellContent
                };

                // Make the cell clickable
                TapGestureRecognizer tap = new TapGestureRecognizer();

                int selectedRow = row;
                int selectedCol = col;

                tap.Tapped += (sender, args) =>
                {
                    PlaceShip(selectedRow, selectedCol);
                };

                cell.GestureRecognizers.Add(tap);

                boardCells[row, col] = cell;

                GameBoardGrid.Add(cell, col + 1, row + 1);

                //Show placement preview on hover
                var pointer = new PointerGestureRecognizer();

                pointer.PointerEntered += (s, e) =>
                    ShowPlacementPreview(selectedRow, selectedCol);

                pointer.PointerMoved += (s, e) =>
                    ShowPlacementPreview(selectedRow, selectedCol);

                pointer.PointerExited += (s, e) =>
                {
                    ignorePreviewUntilMouseExit = false;
                    ClearPlacementPreview();
                };

                cell.GestureRecognizers.Add(pointer);
            }
        }
    }

    private async void PlaceShip(int row, int col)
    {
        ignorePreviewUntilMouseExit = true;
        ClearPlacementPreview();

        previewRow = row;
        previewCol = col;

        ShipTypeDto? selectedShip = ShipPicker.SelectedItem as ShipTypeDto;

        if (selectedShip == null)
        {
            await DisplayAlert("Select a Ship",
                "Please select a ship first.", "OK");
            return;
        }

        string orientation = OrientationPicker.SelectedItem?.ToString()
            ?? "Horizontal";

        // Prevent placing the same ship twice
        if (placedShips.Any(s => s.ShipTypeName == selectedShip.Name))
        {
            await DisplayAlert("Already Placed",
                "You have already placed this ship.", "OK");
            return;
        }

        List<CoordinateDto> coordinates = new();

        // Calculate the ship's coordinates
        for (int i = 0; i < selectedShip.Size; i++)
        {
            int shipRow = row;
            int shipCol = col;

            if (orientation == "Horizontal")
                shipCol += i;
            else
                shipRow += i;

            // Check board boundaries
            if (shipRow >= 10 || shipCol >= 10)
            {
                await DisplayAlert("Invalid Placement",
                    "The ship extends outside the board.", "OK");
                return;
            }

            // Check for overlapping ships
            if (placedShips.SelectMany(s => s.Coordinates)
                .Any(c => c.RowCoord == shipRow &&
                          c.ColCoord == shipCol))
            {
                await DisplayAlert("Invalid Placement",
                    "Ships cannot overlap.", "OK");
                return;
            }

            coordinates.Add(new CoordinateDto
            {
                RowCoord = shipRow,
                ColCoord = shipCol,
                IsHit = false
            });
        }

        // Save the ship locally
        placedShips.Add(new ShipPlacementDto
        {
            ShipTypeName = selectedShip.Name,
            Coordinates = coordinates
        });

        // Remove the placed ship from available choices
        shipTypes.Remove(selectedShip);

        ShipPicker.ItemsSource = null;
        ShipPicker.ItemsSource = shipTypes;

        // Automatically select the next ship
        if (shipTypes.Count > 0)
        {
            ShipPicker.SelectedIndex = 0;
        }
        else
        {
            ShipPicker.SelectedIndex = -1;
        }

        UpdateFleetStatus();

        // Display the ship on the board
        foreach (var coordinate in coordinates)
        {
            DrawPlacedShips();
        }

    }

    private void ShowPlacementPreview(int row, int col)
    {
        if (ignorePreviewUntilMouseExit)
            return;

        // Don't redraw the preview if the mouse hasn't moved
        if (previewRow == row && previewCol == col)
            return;

        // Clear previous preview
        ClearPlacementPreview();

        ShipTypeDto? selectedShip =
            ShipPicker.SelectedItem as ShipTypeDto;

        if (selectedShip == null)
            return;

        string orientation =
            OrientationPicker.SelectedItem?.ToString()
            ?? "Horizontal";

        bool valid = true;

        for (int i = 0; i < selectedShip.Size; i++)
        {
            int shipRow = row;
            int shipCol = col;

            if (orientation == "Horizontal")
                shipCol += i;
            else
                shipRow += i;

            if (shipRow >= 10 || shipCol >= 10)
            {
                valid = false;
                break;
            }

            if (placedShips.SelectMany(s => s.Coordinates)
                .Any(c => c.RowCoord == shipRow &&
                          c.ColCoord == shipCol))
            {
                valid = false;
                break;
            }
        }

        for (int i = 0; i < selectedShip.Size; i++)
        {
            int shipRow = row;
            int shipCol = col;

            if (orientation == "Horizontal")
                shipCol += i;
            else
                shipRow += i;

            if (shipRow >= 10 || shipCol >= 10)
                break;

            boardCells[shipRow, shipCol].BackgroundColor =
                valid
                    ? Color.FromArgb("#AA86EFAC")
                    : Color.FromArgb("#AAFCA5A5");
        }

        previewRow = row;
        previewCol = col;
    }

    private void ClearPlacementPreview()
    {
        for (int row = 0; row < 10; row++)
        {
            for (int col = 0; col < 10; col++)
            {
                boardCells[row, col].BackgroundColor =
                    Color.FromArgb("#55305D78");
            }
        }

        previewRow = null;
        previewCol = null;
    }


    private void DrawPlacedShips()
    {
        PlacementShipGrid.Children.Clear();

        foreach (var ship in placedShips)
        {
            if (ship.Coordinates == null ||
                ship.Coordinates.Count == 0)
                continue;

            int minRow = ship.Coordinates.Min(c => c.RowCoord);
            int minCol = ship.Coordinates.Min(c => c.ColCoord);

            bool horizontal =
                ship.Coordinates.Min(c => c.RowCoord) ==
                ship.Coordinates.Max(c => c.RowCoord);

            string imageName = GetShipImageName(ship.ShipTypeName);

            if (string.IsNullOrEmpty(imageName))
                continue;

            Image shipImage = new Image
            {
                Source = imageName,
                Aspect = Aspect.Fill,
                Opacity = 1.0
            };

            Grid shipContainer = new Grid();
            shipContainer.Children.Add(shipImage);

            PlacementShipGrid.Add(
                shipContainer,
                minCol + 1,
                minRow + 1);

            if (horizontal)
            {
                Grid.SetColumnSpan(shipContainer, ship.Coordinates.Count);

                shipImage.HorizontalOptions = LayoutOptions.Fill;
                shipImage.VerticalOptions = LayoutOptions.Fill;
            }
            else
            {
                Grid.SetRowSpan(shipContainer, ship.Coordinates.Count);

                shipImage.WidthRequest = ship.Coordinates.Count * 62;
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


    private async void FleetSubmitButton_Clicked(
        object sender, EventArgs e)
    {
        // Make sure every ship has been placed
        if (placedShips.Count != totalShipCount)
        {
            await DisplayAlert(
                "Incomplete Fleet",
                "Please place all ships before continuing.",
                "OK");

            return;
        }

        try
        {
            Guid userId = Guid.Parse(Preferences.Get("UserId", ""));

            PlaceFleetRequest request = new PlaceFleetRequest
            {
                GameId = gameId,
                UserId = userId,
                Ships = placedShips
            };

            bool success = await api.PlaceFleetAsync(request);

            if (success)
            {
                FleetSubmitButton.IsEnabled = false;
                FleetSubmitButton.Text = "WAITING FOR OPPONENT...";

                await DisplayAlert(
                    "Fleet Submitted",
                    "Your fleet is ready! Waiting for your opponent.",
                    "OK");

                await CheckOpponentReadyAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async Task CheckOpponentReadyAsync()
    {
        try
        {
            while (true)
            {
                FleetStatusDto? status =
                    await api.GetFleetStatusAsync(gameId);

                if (status != null &&
                    status.User1Ready &&
                    status.User2Ready)
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await DisplayAlert(
                            "Battle Ready!",
                            "Both fleets are ready. Let the battle begin!",
                            "OK");

                        await Navigation.PushAsync(
                            new AttackPage(gameId, isComputerGame));
                    });

                    return;
                }

                // Check again after 3 seconds
                await Task.Delay(3000);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Connection Error",
                ex.Message,
                "OK");
        }
    }

    private void UpdateFleetStatus()
    {
        FleetStatusLabel.Text =
            $"Ships placed: {placedShips.Count}/{totalShipCount}";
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
