using FleetMonitor.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleetMonitor.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register-push-token")]
        public async Task<IActionResult> RegisterPushToken([FromBody] string token)
        {
            var userId = int.Parse(User.FindFirst("userId").Value);
            var user = await _context.Users.FindAsync(userId);

            if (user == null) return NotFound();

            //user.PushToken = token;
            await _context.SaveChangesAsync();

            return Ok("Token registrado exitosamente.");
        }
    }
}
