using FleetMonitor.Api.Data;
using FleetMonitor.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FleetMonitor.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VehiclesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VehiclesController(ApplicationDbContext context)
        {
            _context = context;
        }

        //[HttpGet("status")]
        //public async Task<IActionResult> GetVehiclesStatus()
        //{
        //    var userIsAdmin = User.IsInRole("Admin");

        //    // Subconsulta para obtener el último registro de cada vehículo
        //    var latestSensorData = _context.SensorData
        //        .GroupBy(s => s.VehicleId)
        //        .Select(g => g.OrderByDescending(s => s.Timestamp).First());

        //    var query = from v in _context.Vehicles
        //                join s in latestSensorData on v.VehicleId equals s.VehicleId
        //                select new VehicleDataDto(
        //                    v.VehicleId,
        //                    // Requisito: Enmascarar ID de dispositivo para no-admins
        //                    userIsAdmin ? v.DeviceId : $"DEV-****-{v.DeviceId.Substring(v.DeviceId.Length - 4)}",
        //                    v.LicensePlate,
        //                    s.Latitude,
        //                    s.Longitude,
        //                    s.SpeedKmh
        //                );

        //    return Ok(await query.ToListAsync());
        //}
        [HttpGet("status")]
        public async Task<IActionResult> GetVehiclesStatus()
        {

            // Busca específicamente el claim de "nameidentifier" y verifica si su valor es "admin"
            //var isUserAdmin = Context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value == "admin";
            // Nota que ya no usamos "Context.", sino "User." directamente
            var userIsAdmin = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value == "admin";

            //var userIsAdmin = User.IsInRole("Admin");

            //var userRole = Context.User?.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;


            // 1. Consulta SQL limpia: Usamos 'let' para obtener el último sensor de forma segura y traducible.
            // Proyectamos a un tipo anónimo para extraer solo los datos crudos.
            var rawQuery = from v in _context.Vehicles
                           let s = _context.SensorData
                                           .Where(sd => sd.VehicleId == v.VehicleId)
                                           .OrderByDescending(sd => sd.Timestamp)
                                           .FirstOrDefault()
                           where s != null
                           select new
                           {
                               v.VehicleId,
                               v.DeviceId,
                               v.LicensePlate,
                               s.Latitude,
                               s.Longitude,
                               s.SpeedKmh
                           };

            // Ejecutamos la consulta en la base de datos con ToListAsync()
            var rawData = await rawQuery.ToListAsync();

            // 2. Evaluación del lado del cliente (en memoria):
            // Ahora que los datos están en la memoria de la API, podemos usar funciones de C# libremente.
            var result = rawData.Select(d => new VehicleDataDto(
                d.VehicleId,
                // Usamos la característica de rangos de C# [^4..] que es más limpia que Substring
                userIsAdmin ? d.DeviceId : $"DEV-****-{d.DeviceId[^4..]}",
                d.LicensePlate,
                d.Latitude,
                d.Longitude,
                d.SpeedKmh
            ));

            return Ok(result);
        }

        [HttpGet("{id}/history")] // Define una nueva ruta: /api/Vehicles/123/history
        [Authorize]
        public async Task<IActionResult> GetVehicleHistory(int id)
        {
            // Por simplicidad, traeremos el historial de las últimas 24 horas.
            // En una aplicación real, podrías pasar 'startDate' y 'endDate' como parámetros.
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddHours(-24);

            var history = await _context.SensorData
                .Where(s => s.VehicleId == id) // Solo para el vehículo solicitado
                .Where(s => s.Timestamp >= startDate && s.Timestamp <= endDate) // Dentro del rango de tiempo
                .OrderBy(s => s.Timestamp) // ¡Muy importante para los gráficos!
                .Select(s => new { // Seleccionamos solo los datos que necesitamos
                    s.Timestamp,
                    s.SpeedKmh,
                    s.FuelLevelLiters
                })
                .ToListAsync();

            if (history == null)
            {
                return NotFound("No se encontró historial para el vehículo especificado.");
            }

            return Ok(history);
        }
    }
}
