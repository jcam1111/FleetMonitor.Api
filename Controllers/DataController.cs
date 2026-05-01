using Expo.Server.Client;
using Expo.Server.Models;
using FleetMonitor.Api.Data;
using FleetMonitor.Api.DTOs;
using FleetMonitor.Api.Hubs;
using FleetMonitor.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

using Expo.Server.Client;
using Expo.Server.Models;


namespace FleetMonitor.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<MonitoringHub> _hubContext;

        public DataController(ApplicationDbContext context, IHubContext<MonitoringHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        [HttpPost("ingest")]
        public async Task<IActionResult> IngestData([FromBody] SensorDataIngestDto data)
        {
            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.DeviceId == data.DeviceId);
            if (vehicle == null)
            {
                return NotFound($"Vehículo con DeviceId '{data.DeviceId}' no encontrado.");
            }

            var sensorData = new SensorData
            {
                VehicleId = vehicle.VehicleId,
                Timestamp = data.Timestamp,
                Latitude = data.Latitude,
                Longitude = data.Longitude,
                SpeedKmh = data.SpeedKmh,
                FuelLevelLiters = data.FuelLevelLiters,
                TemperatureCelsius = data.TemperatureCelsius
            };

            _context.SensorData.Add(sensorData);
            await _context.SaveChangesAsync();

            // Enviar actualización de ubicación a todos los clientes a través de WebSocket
            await _hubContext.Clients.All.SendAsync("ReceiveLocationUpdate", new
            {
                vehicle.VehicleId,
                data.Latitude,
                data.Longitude
            });

            // Lógica de cálculo predictivo de combustible
            await CheckFuelLevelAndAlert(vehicle, data.FuelLevelLiters);

            return Ok("Datos recibidos correctamente.");
        }

        private async Task CheckFuelLevelAndAlert(Vehicle vehicle, decimal currentFuelLevel)
        {
            Console.WriteLine($"[DEBUG] Iniciando chequeo de combustible para el vehículo: {vehicle.LicensePlate}");
            Console.WriteLine($"[DEBUG] Nivel de combustible actual: {currentFuelLevel} L, Consumo promedio: {vehicle.AvgFuelConsumptionLph} L/h");

            if (vehicle.AvgFuelConsumptionLph <= 0) return;

            decimal remainingAutonomyHours = currentFuelLevel / vehicle.AvgFuelConsumptionLph;
            Console.WriteLine($"[DEBUG] Autonomía calculada: {remainingAutonomyHours} horas.");

            if (remainingAutonomyHours < 1)
            {
                var alert = new FuelAlert
                {
                    VehicleId = vehicle.VehicleId,
                    Timestamp = DateTime.UtcNow,
                    RemainingAutonomyMinutes = remainingAutonomyHours * 60,
                    FuelLevelAtAlertLiters = currentFuelLevel
                };
                _context.FuelAlerts.Add(alert);
                await _context.SaveChangesAsync();

                // Enviar alerta solo a administradores vía WebSocket
                await _hubContext.Clients.Group("Admin").SendAsync("ReceiveFuelAlert", new
                {
                    vehicle.LicensePlate,
                    alert.RemainingAutonomyMinutes,
                    alert.Timestamp
                });

                // --- LÓGICA DE NOTIFICACIÓN PUSH ---
                // Buscar todos los administradores que tengan un token push
                //var adminsWithTokens = await _context.Users
                //    .Where(u => u.Role == "Admin" && u.PushToken != null)
                //    .ToListAsync();

                //if (adminsWithTokens.Any())
                //{
                //    var expoClient = new PushApiClient();
                //    var pushTickets = new List<PushTicketRequest>();

                //    foreach (var admin in adminsWithTokens)
                //    {
                //        // Verificar si el token es válido para Expo
                //        if (!PushApiClient.IsExponentPushToken(admin.PushToken)) continue;

                //        pushTickets.Add(new PushTicketRequest()
                //        {
                //            To = new List<string> { admin.PushToken },
                //            Title = "Alerta de Combustible Bajo",
                //            Body = $"El vehículo {vehicle.LicensePlate} tiene menos de una hora de autonomía."
                //        });
                //    }

                //    if (pushTickets.Any())
                //    {
                //        var result = await expoClient.PushSendAsync(pushTickets);
                //        // Aquí podrías añadir lógica para manejar errores de envío
                //    }
                //}

                //Console.WriteLine("[DEBUG] Notificación de alerta enviada a SignalR.");

                // --- LÓGICA DE NOTIFICACIÓN PUSH ---
                // Buscar todos los administradores que tengan un token push
                var adminsWithTokens = await _context.Users
                    .Where(u => u.Role == "Admin" 
                    //&& u.PushToken != null
                    )
                    .ToListAsync();

                //if (adminsWithTokens.Any())
                //{
                //    // 1. Filtrar manualmente solo los tokens válidos de Expo
                //    var validTokens = adminsWithTokens
                //        //.Select(a => a.PushToken)
                //        .Select(a => a.UserId)
                //        .Where(token => token.StartsWith("ExponentPushToken[") || token.StartsWith("ExpoPushToken["))
                //        .ToList();

                //    if (validTokens.Any())
                //    {
                //        var expoClient = new PushApiClient();

                //        // 2. Crear un único Ticket para TODOS los administradores usando las propiedades "Push..."
                //        var pushTicket = new PushTicketRequest()
                //        {
                //            PushTo = validTokens, // Enviamos a la lista completa de tokens a la vez
                //            PushTitle = "Alerta de Combustible Bajo",
                //            PushBody = $"El vehículo {vehicle.LicensePlate} tiene menos de una hora de autonomía."
                //        };

                //        // 3. Enviar (PushSendAsync toma un solo objeto PushTicketRequest)
                //        var result = await expoClient.PushSendAsync(pushTicket);

                //        // (Opcional) inspeccionar 'result' para manejar errores de la API de Expo
                //    }
                //}

                Console.WriteLine("[DEBUG] Notificación de alerta enviada a SignalR y Push.");
            }
        }
    }
}
