namespace IMJF.CannonFodder.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipCoordinateController : GenericController<ShipCoordinate, ShipCoordinateManager, CannonFodderEntities>
    {
        public ShipCoordinateController(ILogger<ShipCoordinateController> logger, DbContextOptions<CannonFodderEntities> options) : base(logger, options)
        {
        }
    }
}
