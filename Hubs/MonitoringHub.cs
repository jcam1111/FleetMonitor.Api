using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace FleetMonitor.Api.Hubs
{
    [Authorize]
    public class MonitoringHub : Hub
    {
        // Método para que el servidor envíe actualizaciones de ubicación
        public async Task SendLocationUpdate(object locationData)
        {
            await Clients.All.SendAsync("ReceiveLocationUpdate", locationData);
        }

        // Método para que el servidor envíe alertas solo a administradores
        public async Task SendFuelAlert(object alertData)
        {
            // "Admin" debe coincidir con el valor del Claim de Rol en el JWT
            await Clients.Group("Admin").SendAsync("ReceiveFuelAlert", alertData);
        }

        public override async Task OnConnectedAsync()
        {
            var userRole = Context.User?.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
            //var userRole = Context.User?.FindFirst(c => c.Type == "role")?.Value;
            if (userRole == "Admin")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admin");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // Buena práctica: sacarlo del grupo al desconectarse (aunque SignalR lo hace automáticamente, es bueno ser explícito)
            //if (Context.User.IsInRole("Admin"))
            var userRole = Context.User?.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;
            //var userRole = Context.User?.FindFirst(c => c.Type == "role")?.Value;
            if (userRole == "Admin")
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admin");
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
