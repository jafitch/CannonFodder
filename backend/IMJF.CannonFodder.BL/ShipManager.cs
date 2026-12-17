using IMJF.CannonFodder.BL;
using IMJF.CannonFodder.BL.Models;

namespace IMJF.CannonFodder.BL
{
    public class ShipManager : GenericManager<tblShip>
    {
        public ShipManager(DbContextOptions<CannonFodderEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(Ship ship, bool rollback = false)
        {
            try
            {
                tblShip row = Map<Ship, tblShip>(ship);
                return await base.InsertAsync(row,
                                              e => e.Id == ship.Id,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Ship ship, bool rollback = false)
        {
            try
            {
                tblShip row = Map<Ship, tblShip>(ship);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Ship>> LoadAsync()
        {
            try
            {
                List<Ship> rows = new List<Ship>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblShip, Ship>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<(bool Success, string Message)> PlaceFleetAsync(
                                                            Guid gameId,
                                                            Guid userId,
                                                            List<ShipPlacementDto> ships)
        {
            if (ships == null || ships.Count == 0)
                return (false, "No ships provided.");

            using (var dc = new CannonFodderEntities(options))
            {
                // 1. Verify game exists and user is a participant
                var game = await dc.tblGames.FirstOrDefaultAsync(g => g.Id == gameId);
                if (game == null)
                    return (false, "Game not found.");

                if (game.User1Id != userId && game.User2Id != userId)
                    return (false, "User is not a participant in this game.");

                // 2. Prevent duplicate fleet placement
                bool alreadyPlaced = await dc.tblShips.AnyAsync(s => s.GameId == gameId && s.UserId == userId);
                if (alreadyPlaced)
                    return (false, "Fleet has already been placed for this game.");

                // 3. Load ship types for size & ID validation
                var shipTypes = await dc.tblShipTypes.ToListAsync();
                var occupiedCells = new HashSet<(int Row, int Col)>();
                var newShips = new List<tblShip>();
                var newCoords = new List<tblShipCoordinate>();

                foreach (var shipDto in ships)
                {
                    // Match by ShipTypeId first, or fall back to ShipTypeName
                    var shipType = shipDto.ShipTypeId != Guid.Empty
                        ? shipTypes.FirstOrDefault(t => t.Id == shipDto.ShipTypeId)
                        : shipTypes.FirstOrDefault(t =>
                            t.Name.Equals(shipDto.ShipTypeName, StringComparison.OrdinalIgnoreCase));

                    if (shipType == null)
                        return (false, $"Invalid ship type: {shipDto.ShipTypeName ?? shipDto.ShipTypeId.ToString()}");

                    var coords = shipDto.Coordinates;
                    if (coords == null || coords.Count != shipType.Size)
                        return (false, $"{shipType.Name} requires {shipType.Size} coordinates.");

                    // Check bounds (0-9) and overlaps
                    foreach (var c in coords)
                    {
                        if (c.RowCoord < 0 || c.RowCoord > 9 || c.ColCoord < 0 || c.ColCoord > 9)
                            return (false, $"Coordinate ({c.RowCoord}, {c.ColCoord}) is out of bounds.");

                        if (!occupiedCells.Add((c.RowCoord, c.ColCoord)))
                            return (false, $"Overlapping ship coordinate at ({c.RowCoord}, {c.ColCoord}).");
                    }

                    // Check straight, contiguous horizontal or vertical line
                    bool sameRow = coords.All(c => c.RowCoord == coords[0].RowCoord);
                    bool sameCol = coords.All(c => c.ColCoord == coords[0].ColCoord);

                    if (!sameRow && !sameCol)
                        return (false, $"{shipType.Name} must be placed in a straight horizontal or vertical line.");

                    var ordered = sameRow
                        ? coords.Select(c => c.ColCoord).OrderBy(v => v).ToList()
                        : coords.Select(c => c.RowCoord).OrderBy(v => v).ToList();

                    for (int i = 1; i < ordered.Count; i++)
                    {
                        if (ordered[i] != ordered[i - 1] + 1)
                            return (false, $"{shipType.Name} coordinates must be contiguous.");
                    }

                    // Stage entities
                    var newShipId = Guid.NewGuid();
                    newShips.Add(new tblShip
                    {
                        Id = newShipId,
                        ShipTypeId = shipType.Id,
                        UserId = userId,
                        GameId = gameId,
                        IsSunk = false
                    });

                    foreach (var c in coords)
                    {
                        newCoords.Add(new tblShipCoordinate
                        {
                            Id = Guid.NewGuid(),
                            ShipId = newShipId,
                            RowCoord = c.RowCoord,
                            ColCoord = c.ColCoord,
                            IsHit = false
                        });
                    }
                }

                // 4. Save entire fleet in one transaction
                await dc.tblShips.AddRangeAsync(newShips);
                await dc.tblShipCoordinates.AddRangeAsync(newCoords);
                await dc.SaveChangesAsync();

                return (true, "Fleet placed successfully.");
            }
        }

        public async Task<(bool Success, string Message)> CreateComputerFleetAsync(
    Guid gameId,
    Guid computerUserId)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var shipTypes = await dc.tblShipTypes
                    .Where(s => s.Size > 0)
                    .ToListAsync();

                var random = new Random();
                var ships = new List<ShipPlacementDto>();
                var occupiedCells = new HashSet<(int Row, int Col)>();

                foreach (var shipType in shipTypes)
                {
                    bool placed = false;

                    while (!placed)
                    {
                        bool horizontal = random.Next(2) == 0;

                        int row = random.Next(
                            horizontal ? 10 : 11 - shipType.Size);

                        int col = random.Next(
                            horizontal ? 11 - shipType.Size : 10);

                        var coordinates = new List<CoordinateDto>();

                        for (int i = 0; i < shipType.Size; i++)
                        {
                            int currentRow = row + (horizontal ? 0 : i);
                            int currentCol = col + (horizontal ? i : 0);

                            coordinates.Add(new CoordinateDto
                            {
                                RowCoord = currentRow,
                                ColCoord = currentCol,
                                IsHit = false
                            });
                        }

                        if (coordinates.Any(c =>
                            occupiedCells.Contains((c.RowCoord, c.ColCoord))))
                        {
                            continue;
                        }

                        foreach (var coordinate in coordinates)
                        {
                            occupiedCells.Add((
                                coordinate.RowCoord,
                                coordinate.ColCoord));
                        }

                        ships.Add(new ShipPlacementDto
                        {
                            ShipTypeName = shipType.Name,
                            Coordinates = coordinates
                        });

                        placed = true;
                    }
                }
                return await PlaceFleetAsync(
                                    gameId,
                                    computerUserId,
                                    ships);
            }
        }

        public async Task<List<FleetShipDto>> LoadFleetAsync(Guid gameId, Guid userId)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var ships = await dc.tblShips
                    .Include(s => s.ShipType)
                    .Where(s => s.GameId == gameId &&
                                s.UserId == userId &&
                                s.ShipType.Size > 0)
                    .ToListAsync();

                if (ships.Count == 0)
                    return new List<FleetShipDto>();

                var shipIds = ships.Select(s => s.Id).ToList();
                var coords = await dc.tblShipCoordinates
                    .Where(c => shipIds.Contains(c.ShipId))
                    .ToListAsync();

                return ships.Select(s => new FleetShipDto
                {
                    ShipId = s.Id,
                    ShipTypeId = s.ShipTypeId,
                    ShipTypeName = s.ShipType?.Name ?? "Unknown",
                    Size = s.ShipType?.Size ?? 0,
                    IsSunk = s.IsSunk,
                    Coordinates = coords
                        .Where(c => c.ShipId == s.Id)
                        .Select(c => new CoordinateDto
                        {
                            RowCoord = c.RowCoord,
                            ColCoord = c.ColCoord,
                            IsHit = c.IsHit
                        })
                        .ToList()
                }).ToList();
            }
        }
        public async Task<FleetStatusDto?> GetFleetStatusAsync(Guid gameId)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var game = await dc.tblGames
                    .Include(g => g.User1)
                    .Include(g => g.User2)
                    .FirstOrDefaultAsync(g => g.Id == gameId);

                if (game == null)
                    return null;

                var ships = await dc.tblShips
                    .Include(s => s.ShipType)
                    .Where(s => s.GameId == gameId && s.ShipType.Size > 0)
                    .ToListAsync();

                var user1Ships = ships.Where(s => s.UserId == game.User1Id).ToList();
                var user2Ships = game.User2Id.HasValue
                    ? ships.Where(s => s.UserId == game.User2Id.Value).ToList()
                    : new List<tblShip>();

                return new FleetStatusDto
                {
                    GameId = game.Id,
                    GameState = game.GameState,
                    WinnerId = game.WinnerId,
                    User1Turn = game.User1Turn,

                    User1Id = game.User1Id,
                    User1Username = game.User1?.Username ?? "Player 1",
                    User1Ready = user1Ships.Count > 0,
                    User1ShipsRemaining = user1Ships.Count(s => !s.IsSunk),
                    User1SunkShips = user1Ships
                        .Where(s => s.IsSunk)
                        .Select(s => s.ShipType?.Name ?? "Ship")
                        .ToList(),

                    User2Id = game.User2Id,
                    User2Username = game.User2?.Username,
                    User2Ready = user2Ships.Count > 0,
                    User2ShipsRemaining = user2Ships.Count(s => !s.IsSunk),
                    User2SunkShips = user2Ships
                        .Where(s => s.IsSunk)
                        .Select(s => s.ShipType?.Name ?? "Ship")
                        .ToList()
                };
            }
        }

        public async Task<string[,]> GenerateShipReportAsync()
        {
            try
            {
                Expression<Func<tblShip, object>>[] includeProperties = new Expression<Func<tblShip, object>>[1];
                includeProperties[0] = x => x.ShipType;

                Func<tblShip, ShipReport> mapFunction = ship =>
                {
                    return new ShipReport
                    {
                        Id = ship.Id.ToString(),
                        ShipTypeName = ship.ShipType?.Name ?? "Unknown",
                        GameId = ship.GameId.ToString(),
                        OwnerId = ship.UserId.ToString(),
                        IsSunk = ship.IsSunk ? "Yes" : "No"
                    };
                };

                string[] columns = new[] { "Id", "ShipTypeName", "GameId", "OwnerId", "IsSunk" };
                return await GenerateReportAsync(mapFunction, columns, null, includeProperties);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}

