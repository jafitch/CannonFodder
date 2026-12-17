namespace IMJF.CannonFodder.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipTypeController : GenericController<ShipType, ShipTypeManager, CannonFodderEntities>
    {
        public ShipTypeController(ILogger<ShipTypeController> logger, DbContextOptions<CannonFodderEntities> options) : base(logger, options)
        {
        }
    }
}
