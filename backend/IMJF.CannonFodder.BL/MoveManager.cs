using IMJF.CannonFodder.BL;
using IMJF.CannonFodder.BL.Models;

namespace IMJF.CannonFodder.BL
{
    public class MoveManager : GenericManager<tblMove>
    {
        public MoveManager(DbContextOptions<CannonFodderEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(Move move, bool rollback = false)
        {
            try
            {
                tblMove row = Map<Move, tblMove>(move);
                return await base.InsertAsync(row,
                                              e => e.Id == move.Id,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Move move, bool rollback = false)
        {
            try
            {
                tblMove row = Map<Move, tblMove>(move);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Move>> LoadAsync()
        {
            try
            {
                List<Move> rows = new List<Move>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblMove, Move>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<FireResultDto> FireShotAsync(Guid gameId, Guid attackUserId, int rowCoord, int colCoord)
        {
            if (rowCoord < 0 || rowCoord > 9 || colCoord < 0 || colCoord > 9)
                return new FireResultDto { Success = false, Message = "Coordinates out of bounds." };

            using (var dc = new CannonFodderEntities(options))
            {
                // 1. Validate game state and participants
                var game = await dc.tblGames.FirstOrDefaultAsync(g => g.Id == gameId);
                if (game == null)
                    return new FireResultDto { Success = false, Message = "Game not found." };

                if (game.GameState != "In Progress")
                    return new FireResultDto { Success = false, Message = $"Game is not in progress (current state: {game.GameState})." };

                if (!game.User2Id.HasValue)
                    return new FireResultDto { Success = false, Message = "Waiting for an opponent to join." };

                bool isUser1 = game.User1Id == attackUserId;
                bool isUser2 = game.User2Id.Value == attackUserId;

                if (!isUser1 && !isUser2)
                    return new FireResultDto { Success = false, Message = "User is not a participant in this game." };

                // 2. Validate turn order
                if ((isUser1 && !game.User1Turn) || (isUser2 && game.User1Turn))
                    return new FireResultDto { Success = false, Message = "It is not your turn." };

                // 3. Verify both players have placed their fleets
                Guid defenderId = isUser1 ? game.User2Id.Value : game.User1Id;
                bool attackerReady = await dc.tblShips.AnyAsync(s => s.GameId == gameId && s.UserId == attackUserId);
                bool defenderReady = await dc.tblShips.AnyAsync(s => s.GameId == gameId && s.UserId == defenderId);

                if (!attackerReady || !defenderReady)
                    return new FireResultDto { Success = false, Message = "Both players must place their fleets before firing." };

                // 4. Prevent firing at the same coordinate twice
                bool alreadyFired = await dc.tblMoves.AnyAsync(m =>
                    m.GameId == gameId &&
                    m.AttackUserId == attackUserId &&
                    m.RowCoord == rowCoord &&
                    m.ColCoord == colCoord);

                if (alreadyFired)
                    return new FireResultDto { Success = false, Message = "You have already fired at this coordinate." };

                // 5. Check opponent's ship coordinates for a hit
                var hitCoord = await dc.tblShipCoordinates
                    .Include(c => c.Ship)
                        .ThenInclude(s => s.ShipType)
                    .FirstOrDefaultAsync(c =>
                        c.Ship.GameId == gameId &&
                        c.Ship.UserId == defenderId &&
                        c.RowCoord == rowCoord &&
                        c.ColCoord == colCoord);

                bool isHit = hitCoord != null;
                bool isSunk = false;
                string? sunkShipName = null;
                bool isGameOver = false;

                if (isHit && hitCoord != null)
                {
                    hitCoord.IsHit = true;

                    // Check if any OTHER coordinates on this ship are still unhit
                    bool hasRemainingCoords = await dc.tblShipCoordinates.AnyAsync(c =>
                        c.ShipId == hitCoord.ShipId &&
                        c.Id != hitCoord.Id &&
                        !c.IsHit);

                    if (!hasRemainingCoords)
                    {
                        hitCoord.Ship.IsSunk = true;
                        isSunk = true;
                        sunkShipName = hitCoord.Ship.ShipType?.Name ?? "Ship";

                        // Check if any OTHER opponent ships are still afloat
                        bool hasRemainingShips = await dc.tblShips.AnyAsync(s =>
                            s.GameId == gameId &&
                            s.UserId == defenderId &&
                            s.Id != hitCoord.ShipId &&
                            !s.IsSunk);

                        if (!hasRemainingShips)
                        {
                            isGameOver = true;
                            game.WinnerId = attackUserId;
                            game.GameState = "Completed";
                            game.EndedAt = DateTime.UtcNow;
                        }
                    }
                }

                // 6. Record the move and flip the turn
                var newMove = new tblMove
                {
                    Id = Guid.NewGuid(),
                    GameId = gameId,
                    AttackUserId = attackUserId,
                    RowCoord = rowCoord,
                    ColCoord = colCoord,
                    Result = isHit ? "Hit" : "Miss"
                };

                await dc.tblMoves.AddAsync(newMove);

                if (!isGameOver)
                    game.User1Turn = !game.User1Turn;

                await dc.SaveChangesAsync();

                return new FireResultDto
                {
                    Success = true,
                    Message = isGameOver
                        ? $"Direct hit! You sunk the {sunkShipName} and won the battle!"
                        : isSunk
                            ? $"Direct hit! You sunk the enemy {sunkShipName}!"
                            : isHit ? "Direct hit!" : "Splash! Missed.",
                    RowCoord = rowCoord,
                    ColCoord = colCoord,
                    IsHit = isHit,
                    Result = newMove.Result,
                    IsSunk = isSunk,
                    SunkShipName = sunkShipName,
                    IsGameOver = isGameOver,
                    WinnerId = game.WinnerId,
                    User1Turn = game.User1Turn
                };
            }
        }

        public async Task<List<GameMoveDto>> LoadMovesByGameAsync(Guid gameId)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                return await dc.tblMoves
                    .Where(m => m.GameId == gameId)
                    .Select(m => new GameMoveDto
                    {
                        Id = m.Id,
                        GameId = m.GameId,
                        AttackUserId = m.AttackUserId,
                        RowCoord = m.RowCoord,
                        ColCoord = m.ColCoord,
                        Result = m.Result
                    })
                    .ToListAsync();
            }
        }

        public async Task<FireResultDto> ComputerTakeTurnAsync(Guid gameId, GeminiService? geminiService = null)
        {
            int row;
            int col;

            using (var dc = new CannonFodderEntities(options))
            {
                var game = await dc.tblGames
                    .FirstOrDefaultAsync(g => g.Id == gameId);

                if (game == null)
                    return new FireResultDto { Success = false, Message = "Game not found." };

                if (game.GameState != "In Progress" ||
                    game.User2Id != GameConstants.ComputerUserId ||
                    game.User1Turn)
                {
                    return new FireResultDto { Success = false, Message = "It is not the computer's turn." };
                }

                // Include IsHit (or m.Result == "Hit") so Gemini can hunt around hits
                var previousShots = await dc.tblMoves
                    .Where(m =>
                        m.GameId == gameId &&
                        m.AttackUserId == GameConstants.ComputerUserId)
                    .Select(m => new { m.RowCoord, m.ColCoord, IsHit = m.Result == "Hit" }) // swap to m.IsHit if bool
                    .ToListAsync();

                var availableCoordinates = (
                    from r in Enumerable.Range(0, 10)
                    from c in Enumerable.Range(0, 10)
                    where !previousShots.Any(s => s.RowCoord == r && s.ColCoord == c)
                    select (Row: r, Col: c)
                ).ToList();

                if (availableCoordinates.Count == 0)
                    return new FireResultDto { Success = false, Message = "The computer has no available targets." };

                // Ask Gemini first; fall back to your partner's random picker if unavailable or invalid
                (int Row, int Col)? aiTarget = null;
                if (geminiService != null)
                {
                    var shotHistory = previousShots.Select(s => (s.RowCoord, s.ColCoord, s.IsHit));
                    var candidate = await geminiService.GetNextShotAsync(shotHistory);

                    if (availableCoordinates.Contains(candidate))
                        aiTarget = candidate;
                }

                var target = aiTarget ?? availableCoordinates[Random.Shared.Next(availableCoordinates.Count)];
                row = target.Row;
                col = target.Col;
            }

            return await FireShotAsync(gameId, GameConstants.ComputerUserId, row, col);
        }

        public async Task<string[,]> GenerateMoveReportAsync()
        {
            try
            {
                Expression<Func<tblMove, object>>[]? includeProperties = null;

                Func<tblMove, MoveReport> mapFunction = move =>
                {
                    return new MoveReport
                    {
                        Id = move.Id.ToString(),
                        GameId = move.GameId.ToString(),
                        AttackUserId = move.AttackUserId.ToString(),
                        RowCoord = move.RowCoord.ToString(),
                        ColCoord = move.ColCoord.ToString(),
                        Result = move.Result
                    };
                };

                string[] columns = new[] { "Id", "GameId", "AttackUserId", "RowCoord", "ColCoord", "Result" };
                return await GenerateReportAsync(mapFunction, columns, null, includeProperties);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
