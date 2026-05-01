namespace FleetMonitor.Api.DTOs
{
    public record VehicleDataDto(
        int VehicleId,
        string DeviceId, // Este será el campo a enmascarar
        string LicensePlate,
        decimal Latitude,
        decimal Longitude,
        int SpeedKmh
    );
}
