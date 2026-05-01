using System.ComponentModel.DataAnnotations;

namespace FleetMonitor.Api.Models
{
    // Models/Vehicle.cs
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        public string DeviceId { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public string? Model { get; set; }
        // Consumo promedio en litros por hora
        public decimal AvgFuelConsumptionLph { get; set; }
        public List<SensorData> SensorData { get; set; } = new List<SensorData>();
    }
}
