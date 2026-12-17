namespace IMJF.CannonFodder.API.Controllers
{
    public class PlaceFleetRequest
    {
        public Guid GameId { get; set; }
        public Guid UserId { get; set; }
        public List<ShipPlacementDto> Ships { get; set; } = new();
    }
    [Route("api/[controller]")]
    [ApiController]
    public class ShipController : GenericController<Ship, ShipManager, CannonFodderEntities>
    {
        public ShipController(ILogger<ShipController> logger, DbContextOptions<CannonFodderEntities> options) : base(logger, options)
        {
        }
        // POST: https://localhost:7175/api/Ship/place-fleet
        [HttpPost("place-fleet")]
        public async Task<ActionResult<object>> PlaceFleet([FromBody] PlaceFleetRequest request)
        {
            if (request.GameId == Guid.Empty || request.UserId == Guid.Empty)
                return BadRequest(new { message = "GameId and UserId are required." });

            try
            {
                var (success, message) = await new ShipManager(options, logger)
                    .PlaceFleetAsync(request.GameId, request.UserId, request.Ships);

                if (!success)
                    return BadRequest(new { message });

                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// getting fleet information based on game and user
        /// </summary>
        /// <param name="gameId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("fleet/{gameId}/{userId}")]
        public async Task<ActionResult<List<FleetShipDto>>> GetFleet(Guid gameId, Guid userId)
        {
            try
            {
                var fleet = await new ShipManager(options, logger).LoadFleetAsync(gameId, userId);
                return Ok(fleet);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// getting ship status for a specific game
        /// </summary>
        /// <param name="gameId"></param>
        /// <returns></returns>
        [HttpGet("status/{gameId}")]
        public async Task<ActionResult<FleetStatusDto>> GetFleetStatus(Guid gameId)
        {
            try
            {
                var status = await new ShipManager(options, logger).GetFleetStatusAsync(gameId);
                if (status == null)
                    return NotFound(new { message = "Game not found." });

                return Ok(status);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }

}
