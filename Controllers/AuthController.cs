using FleetMonitor.Api.Data;
using FleetMonitor.Api.DTOs;
using FleetMonitor.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetMonitor.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(ApplicationDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginRequest.Username);

            // NOTA: En producción, compara el hash de la contraseña, no el texto plano.
            // Esto es solo para demostración.
            //if (user == null || user.PasswordHash != loginRequest.Password)
            //{
            //    return Unauthorized("Credenciales inválidas.");
            //}

            // ¡AQUÍ ESTÁ EL CAMBIO DE SEGURIDAD!
            // Antes: if (user == null || user.PasswordHash != loginRequest.Password)
            // Ahora, usamos BCrypt para verificar de forma segura.
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
            {
                return Unauthorized("Credenciales inválidas.");
            }

            var token = _tokenService.GenerateToken(user);
            return Ok(new { token });
        }
    }
}
