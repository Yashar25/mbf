namespace Scratch_Catch.Application.MainDomain.Vehicles.Commands.Handlers;
public class UpdateProfileCommandHandler (IVehicleRepository vehicleRepository, ISender sender) : ICommandHandler<UpdateVehicleCommand> {
    public async Task<Result> Handle (UpdateVehicleCommand request, CancellationToken cancellationToken) {
#pragma warning disable CS8604 // Possible null reference argument.
        var vehicle = await vehicleRepository.GetAsync(request.vin, request.Sid, cancellationToken);
#pragma warning restore CS8604 // Possible null reference argument.
        if (vehicle == null)
            return Result.Failure(DomainErrors.Vehicle.VehicleNotFound);

        vehicle.Update(
        request.vin,
        request.manufacturer,
        request.make,
        request.model,
        request.modelYear,
        request.vehicleType,
        request.bodyClass,
        request.engineCylinders,
        request.plantCountry,
        request.plantState,
        request.vehicleProductionDate,
        request.vehicleWeight,
        request.plateNumber,
        request.bodyColer,
        request.description,
        request.picUrl,
        request.available
            );
        await vehicleRepository.UpdateAsync(vehicle, cancellationToken);

        return Result.Success(vehicle);
    }
}