using System.ComponentModel.DataAnnotations;

namespace FleetMonitor.Api.Models
{
    // Models/SensorData.cs
    public class SensorData
    {

        [Key] 
        public long DataId { get; set; }
        public int VehicleId { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int SpeedKmh { get; set; }
        public decimal FuelLevelLiters { get; set; }
        public decimal TemperatureCelsius { get; set; }
        public Vehicle? Vehicle { get; set; }
    }
}
