namespace FleetMonitor.Api.DTOs
{
    // DTOs/SensorDataIngestDto.cs
    public record SensorDataIngestDto(
        string DeviceId,
        DateTime Timestamp,
        decimal Latitude,
        decimal Longitude,
        int SpeedKmh,
        decimal FuelLevelLiters,
        decimal TemperatureCelsius
    );
}
