using System.ComponentModel.DataAnnotations;

namespace FleetMonitor.Api.Models
{
    // Models/FuelAlert.cs
    public class FuelAlert
    {
        [Key]
        public int AlertId { get; set; }
        public int VehicleId { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal RemainingAutonomyMinutes { get; set; }
        public decimal FuelLevelAtAlertLiters { get; set; }
        public bool Acknowledged { get; set; } = false;
        public Vehicle? Vehicle { get; set; }
    }
}
