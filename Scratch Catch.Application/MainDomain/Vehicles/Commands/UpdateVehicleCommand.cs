namespace Scratch_Catch.Application.MainDomain.Vehicles.Commands;
public sealed record UpdateVehicleCommand (
    string? vin,
        string? manufacturer,
        string? make,
        string? model,
        string? modelYear,
        string? vehicleType,
        string? bodyClass,
        string? engineCylinders,
        string? plantCountry,
        string? plantState,
        string? vehicleProductionDate,
        string? vehicleWeight,
        string? plateNumber,
        string? bodyColer,
        string? description,
        string? picUrl,
        int available,
        Guid Sid
    ) : ICommand;
