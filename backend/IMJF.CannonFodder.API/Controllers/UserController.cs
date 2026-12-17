using IMJF.CannonFodder.API.Helpers;
using IMJF.CannonFodder.API.Models;
using IMJF.CannonFodder.API.Services;
using IMJF.CannonFodder.BL;
using IMJF.CannonFodder.BL.Models;
using IMJF.CannonFodder.PL.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMJF.CannonFodder.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : GenericController<User, UserManager, CannonFodderEntities>
    {
        private readonly IUserService userService;

        public UserController(ILogger<UserController> logger,
                              DbContextOptions<CannonFodderEntities> options,
                              IUserService userService) : base(logger, options)
        {
            this.userService = userService;
        }

        [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticateRequest model)
        {
            var response = userService.Authenticate(model);

            if (response == null)
            {
                return BadRequest(new { message = "Username or password is incorrect" });
            }

            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<ActionResult<object>> Register([FromBody] AuthenticateRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest(new { message = "Username and password are required." });

            try
            {
                var user = new User
                {
                    Username = model.Username.Trim(),
                    Password = model.Password
                };

                Guid newId = await new UserManager(options, logger).InsertAsync(user);

                if (newId == Guid.Empty)
                    return Conflict(new { message = "Username is already taken." });

                return Ok(new { id = newId.ToString(), username = user.Username });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
    }
}