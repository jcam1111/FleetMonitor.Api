using Microsoft.AspNetCore.Mvc;

namespace FleetMonitor.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UtilityController : ControllerBase
    {
        // ADVERTENCIA: Este endpoint es solo para desarrollo.
        // ¡Debe ser eliminado antes de pasar a producción!
        [HttpGet("hash/{password}")]
        public IActionResult HashPassword(string password)
        {
            // Genera un hash con un "work factor" de 12 (muy seguro)
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, 12);
            return Ok(new { Original = password, Hash = hashedPassword });
        }
    }
}
