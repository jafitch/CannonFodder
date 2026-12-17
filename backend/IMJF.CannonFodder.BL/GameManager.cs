using IMJF.CannonFodder.BL;
using IMJF.CannonFodder.BL.Models;

namespace IMJF.CannonFodder.BL
{
    public class GameManager : GenericManager<tblGame>
    {
        private readonly ILogger logger;

        public GameManager(DbContextOptions<CannonFodderEntities> options, ILogger logger) : base(options, logger)
        {
            this.logger = logger;
        }

        public async Task<Guid> InsertAsync(Game game, bool rollback = false)
        {
            try
            {
                tblGame row = Map<Game, tblGame>(game);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Game game, bool rollback = false)
        {
            try
            {
                tblGame row = Map<Game, tblGame>(game);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Game>> LoadAsync()
        {
            try
            {
                List<Game> rows = new List<Game>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblGame, Game>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Game>> LoadJoinableAsync(Guid? userId = null)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var games = await dc.tblGames
                .Include(g => g.User1)
                .Where(g =>
                g.GameState == "Joinable" ||
                (userId.HasValue &&
                g.GameState == "In Progress" &&
                (g.User1Id == userId.Value || g.User2Id == userId.Value))
                )
                .ToListAsync();
                return games.Select(g =>
                {
                    var game = Map<tblGame, Game>(g);
                    game.HostUsername = g.User1?.Username ?? "Unknown";
                    return game;
                }).ToList();
            }
        }


        public async Task<Game> CreateNewGameAsync()
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var newRow = new tblGame
                {
                    Id = Guid.NewGuid(),
                    GameState = "Joinable",
                    User1Turn = true
                };

                dc.tblGames.Add(newRow);
                await dc.SaveChangesAsync();

                return new Game
                {
                    Id = newRow.Id,
                    GameState = newRow.GameState
                };
            }
        }
        public async Task<Game> CreateNewGameAsync(Guid user1Id)
        {
            var newGame = new tblGame
            {
                Id = Guid.NewGuid(),
                User1Id = user1Id,
                GameState = "Joinable",
                User1Turn = true,
                StartedAt = DateTime.UtcNow
            };

            using (var dc = new CannonFodderEntities(options))
            {
                dc.tblGames.Add(newGame);
                await dc.SaveChangesAsync();
            }

            return Map<tblGame, Game>(newGame);
        }

        public async Task<Game> CreateComputerGameAsync(Guid user1Id)
        {
            await EnsureComputerUserExistsAsync();

            Game game;

            using (var dc = new CannonFodderEntities(options))
            {
                var existingGame = await dc.tblGames
                    .FirstOrDefaultAsync(g =>
                        g.User1Id == user1Id &&
                        g.User2Id == GameConstants.ComputerUserId &&
                        g.GameState == "In Progress" &&
                        g.WinnerId == null);

                if (existingGame != null)
                {
                    game = Map<tblGame, Game>(existingGame);
                    game.User2Id = existingGame.User2Id;
                }
                else
                {
                    var newGame = new tblGame
                    {
                        Id = Guid.NewGuid(),
                        User1Id = user1Id,
                        User2Id = GameConstants.ComputerUserId,
                        User1Turn = true,
                        GameState = "In Progress",
                        StartedAt = DateTime.UtcNow
                    };

                    dc.tblGames.Add(newGame);
                    await dc.SaveChangesAsync();

                    game = Map<tblGame, Game>(newGame);
                    game.User2Id = newGame.User2Id;
                }
            }

            // Create the computer fleet if one doesn't exist
            using (var dc = new CannonFodderEntities(options))
            {
                bool computerFleetExists = await dc.tblShips.AnyAsync(s =>
                    s.GameId == game.Id &&
                    s.UserId == GameConstants.ComputerUserId);

                if (!computerFleetExists)
                {
                    var shipManager = new ShipManager(options, logger);

                    var result = await shipManager.CreateComputerFleetAsync(
                        game.Id,
                        GameConstants.ComputerUserId);

                    if (!result.Success)
                        throw new Exception(result.Message);
                }
            }

            return game;
        }

        public async Task EnsureComputerUserExistsAsync()
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var computerUser = await dc.tblUsers
                    .FirstOrDefaultAsync(u => u.Id == GameConstants.ComputerUserId);

                if (computerUser == null)
                {
                    dc.tblUsers.Add(new tblUser
                    {
                        Id = GameConstants.ComputerUserId,
                        Username = "Computer",
                        Password = "COMPUTER"
                    });

                    await dc.SaveChangesAsync();
                }
            }
        }

        public async Task<Game?> JoinGameAsync(Guid gameId, Guid user2Id)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var tblGame = await dc.tblGames.FirstOrDefaultAsync(g => g.Id == gameId);

                if (tblGame == null)
                    return null;

                // Rejoining an active match: allow only User1 or User2
                if (tblGame.GameState == "In Progress")
                {
                    if (tblGame.User1Id == user2Id || tblGame.User2Id == user2Id)
                        return Map<tblGame, Game>(tblGame);

                    return null;
                }

                if (tblGame.GameState != "Joinable")
                    return null;

                // Host re-entering their own waiting lobby
                if (tblGame.User1Id == user2Id)
                    return Map<tblGame, Game>(tblGame);

                // Second player joining: lock in User2Id and start the match
                tblGame.User2Id = user2Id;
                tblGame.GameState = "In Progress";

                await dc.SaveChangesAsync();
                return Map<tblGame, Game>(tblGame);
            }
        }
        public async Task<Game?> ForfeitGameAsync(Guid gameId, Guid forfeitingUserId)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var tblGame = await dc.tblGames.FirstOrDefaultAsync(g => g.Id == gameId);

                if (tblGame == null || tblGame.GameState == "Completed")
                    return null;

                if (tblGame.GameState == "Joinable")
                {
                    // Only the host can cancel a waiting lobby
                    if (tblGame.User1Id != forfeitingUserId)
                        return null;

                    tblGame.WinnerId = null;
                    tblGame.GameState = "Completed";
                }
                else if (tblGame.GameState == "In Progress")
                {
                    if (tblGame.User1Id == forfeitingUserId)
                        tblGame.WinnerId = tblGame.User2Id;
                    else if (tblGame.User2Id == forfeitingUserId)
                        tblGame.WinnerId = tblGame.User1Id;
                    else
                        return null; // Caller is not in this match

                    tblGame.GameState = "Completed";
                }
                else
                {
                    return null;
                }

                await dc.SaveChangesAsync();
                return Map<tblGame, Game>(tblGame);
            }
        }
        public async Task<PlayerHistoryDto> LoadHistoryAsync(Guid userId)
        {
            using (var dc = new CannonFodderEntities(options))
            {
                var completedGames = await dc.tblGames
                    .Include(g => g.User1)
                    .Include(g => g.User2)
                    .Where(g => g.GameState == "Completed" &&
                                (g.User1Id == userId || g.User2Id == userId))
                    .OrderByDescending(g => g.EndedAt ?? g.StartedAt)
                    .ToListAsync();

                var matches = completedGames.Select(g =>
                {
                    bool isUser1 = g.User1Id == userId;
                    return new MatchHistoryItemDto
                    {
                        GameId = g.Id,
                        OpponentId = isUser1 ? g.User2Id : g.User1Id,
                        OpponentUsername = isUser1
                            ? (g.User2?.Username ?? "No Opponent")
                            : (g.User1?.Username ?? "Unknown"),
                        Won = g.WinnerId == userId,
                        StartedAt = g.StartedAt,
                        EndedAt = g.EndedAt
                    };
                }).ToList();

                int wins = matches.Count(m => m.Won);
                int losses = matches.Count - wins;
                double winRate = matches.Count > 0
                    ? Math.Round((double)wins / matches.Count * 100, 1)
                    : 0;

                return new PlayerHistoryDto
                {
                    UserId = userId,
                    TotalGames = matches.Count,
                    Wins = wins,
                    Losses = losses,
                    WinRate = winRate,
                    Matches = matches
                };
            }
        }

        public async Task<string[,]> GenerateGameReportAsync(string? gameState = null)
        {
            try
            {
                Expression<Func<tblGame, object>>[] includeProperties = new Expression<Func<tblGame, object>>[3];
                includeProperties[0] = x => x.User1;
                includeProperties[1] = x => x.User2;
                includeProperties[2] = x => x.Winner;

                Expression<Func<tblGame, bool>>? filter = null;
                if (!string.IsNullOrEmpty(gameState))
                    filter = g => g.GameState == gameState;

                Func<tblGame, GameReport> mapFunction = game =>
                {
                    return new GameReport
                    {
                        HostUsername = game.User1?.Username ?? "Unknown",
                        OpponentUsername = game.User2?.Username ?? "Waiting",
                        GameState = game.GameState,
                        WinnerUsername = game.Winner?.Username ?? "No winner",
                        StartedAt = game.StartedAt.ToString("g"),
                        EndedAt = game.EndedAt?.ToString("g") ?? "In Progress"
                    };
                };

                string[] columns = new[] { "HostUsername", "OpponentUsername", "GameState", "WinnerUsername", "StartedAt", "EndedAt" };
                return await GenerateReportAsync(mapFunction, columns, filter, includeProperties);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
