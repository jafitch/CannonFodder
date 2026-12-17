using Microsoft.AspNetCore.SignalR;
using IMJF.CannonFodder.API.Hubs;

namespace IMJF.CannonFodder.API.Controllers
{
    public class FireShotRequest
    {
        public Guid GameId { get; set; }
        public Guid AttackUserId { get; set; }
        public int RowCoord { get; set; }
        public int ColCoord { get; set; }
        
    }
    [Route("api/[controller]")]
    [ApiController]
    public class MoveController : GenericController<Move, MoveManager, CannonFodderEntities>
    {
        private readonly GeminiService _geminiService;
        private readonly IHubContext<CannonFodderHub> hubContext;

        public MoveController(
            ILogger<MoveController> logger,
            DbContextOptions<CannonFodderEntities> options,
            IHubContext<CannonFodderHub> hubContext,
            GeminiService geminiService) : base(logger, options)
            
        {
            this.hubContext = hubContext;
            _geminiService = geminiService;
        }
        /// <summary>
        /// adding an attack
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("fire")]
        public async Task<ActionResult<FireResultDto>> FireShot(
    [FromBody] FireShotRequest request)
        {
            if (request.GameId == Guid.Empty || request.AttackUserId == Guid.Empty)
                return BadRequest(new { message = "GameId and AttackUserId are required." });

            try
            {
                var manager = new MoveManager(options, logger);

                // Process the player's attack
                var result = await manager.FireShotAsync(
                    request.GameId,
                    request.AttackUserId,
                    request.RowCoord,
                    request.ColCoord);

                if (!result.Success)
                    return BadRequest(result);

                // Notify players in this game that an attack occurred
                string gameGroup = request.GameId.ToString();

                await hubContext.Clients.Group(gameGroup)
                    .SendAsync(
                        "ReceiveAttack",
                        request.RowCoord,
                        request.ColCoord);

                // Notify players whether the attack hit or missed
                await hubContext.Clients.Group(gameGroup)
                    .SendAsync(
                        "AttackResult",
                        request.RowCoord,
                        request.ColCoord,
                        result.IsHit);

                // If this is a computer game and the player just fired,
                // let the computer immediately take its turn.
                //if (!result.IsGameOver &&
                //    request.AttackUserId != GameConstants.ComputerUserId)
                //{
                //    var computerResult = await manager.ComputerTakeTurnAsync(
                //        request.GameId);

                //    if (!computerResult.Success)
                //        return StatusCode(500, computerResult);

                //    result.Message += $"\n\nComputer: {computerResult.Message}";
                //}

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// getting all moves based on game
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        [HttpGet("game/{gameId}")]
        public async Task<ActionResult<List<GameMoveDto>>> GetMovesByGame(Guid gameId)
        {
            try
            {
                var moves = await new MoveManager(options, logger).LoadMovesByGameAsync(gameId);
                return Ok(moves);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// added a computer turn based on gameid
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        [HttpPost("computer-turn/{gameId}")]
        public async Task<ActionResult<FireResultDto>> ComputerTurn(Guid gameId)
        {
            try
            {
                var result = await new MoveManager(options, logger)
                    .ComputerTakeTurnAsync(gameId, _geminiService);

                if (!result.Success)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
