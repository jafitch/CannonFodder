namespace IMJF.CannonFodder.API.Controllers
{
    public class CreateGameRequest
    {
        public Guid User1Id { get; set; }
    }

    public class JoinGameRequest
    {
        public Guid GameId { get; set; }
        public Guid User2Id { get; set; }
    }
    public class ForfeitGameRequest
    {
        public Guid GameId { get; set; }
        public Guid UserId { get; set; }
    }
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : GenericController<Game, GameManager, CannonFodderEntities>
    {
        public GameController(ILogger<GameController> logger, DbContextOptions<CannonFodderEntities> options)
            : base(logger, options)
        {
        }

        /// <summary>
        /// Get list of joinable games
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("joinable")]
        public async Task<ActionResult<IEnumerable<object>>> GetJoinableGames([FromQuery] Guid? userId = null)
        {
            try
            {
                var games = await new GameManager(options, logger).LoadJoinableAsync(userId);

                var result = games.Select(g => new
                {
                    id = g.Id.ToString(),
                    gameState = g.GameState,
                    hostUsername = g.HostUsername
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// create a new game
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("create")]
        public async Task<ActionResult<object>> CreateGame([FromBody] CreateGameRequest request)
        {
            if (request.User1Id == Guid.Empty)
                return BadRequest(new { message = "User1Id is required." });

            try
            {
                var createdGame = await new GameManager(options, logger).CreateNewGameAsync(request.User1Id);

                return Ok(new
                {
                    id = createdGame.Id.ToString(),
                    gameState = createdGame.GameState,
                    user1Id = createdGame.User1Id.ToString(),
                   
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// create a game against the computer
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("create-computer")]
        public async Task<ActionResult<Game>> CreateComputerGame([FromBody] CreateGameRequest request)
        {
            var game = await new GameManager(options, logger)
                .CreateComputerGameAsync(request.User1Id);

            return Ok(game);
        }

        /// <summary>
        /// Joining a game
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("join")]
        public async Task<ActionResult<object>> JoinGame([FromBody] JoinGameRequest request)
        {
            if (request.GameId == Guid.Empty || request.User2Id == Guid.Empty)
                return BadRequest(new { message = "GameId and User2Id are required." });

            try
            {
                var joinedGame = await new GameManager(options, logger).JoinGameAsync(request.GameId, request.User2Id);

                if (joinedGame == null)
                    return BadRequest(new { message = "Game is not available to join." });

                return Ok(new
                {
                    id = joinedGame.Id.ToString(),
                    gameState = joinedGame.GameState,
                    user1Id = joinedGame.User1Id.ToString(),
                    user2Id = joinedGame.User2Id.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// forfeiting a game
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("forfeit")]
        public async Task<ActionResult<object>> ForfeitGame([FromBody] ForfeitGameRequest request)
        {
            if (request.GameId == Guid.Empty || request.UserId == Guid.Empty)
                return BadRequest(new { message = "GameId and UserId are required." });

            try
            {
                var game = await new GameManager(options, logger).ForfeitGameAsync(request.GameId, request.UserId);

                if (game == null)
                    return BadRequest(new { message = "Unable to forfeit this game." });

                return Ok(new
                {
                    id = game.Id.ToString(),
                    gameState = game.GameState,
                    winnerId = game.WinnerId?.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// Get History for users
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("history/{userId}")]
        public async Task<ActionResult<PlayerHistoryDto>> GetHistory(Guid userId)
        {
            if (userId == Guid.Empty)
                return BadRequest(new { message = "UserId is required." });

            try
            {
                var history = await new GameManager(options, logger).LoadHistoryAsync(userId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}