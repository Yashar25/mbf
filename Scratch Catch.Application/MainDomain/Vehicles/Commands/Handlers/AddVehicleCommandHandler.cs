namespace Scratch_Catch.Application.MainDomain.Vehicles.Commands.Handlers;
public class AddVehicleCommandHandler (IVehicleRepository repository) : ICommandHandler<AddVehicleCommand> {
    public async Task<Result> Handle (AddVehicleCommand request, CancellationToken cancellationToken) {
        {
            var result = await repository.GetAsync(request.vin, request.sellerid, cancellationToken);
            if (result == null) {
                var vehicle = Vehicle.Create(
                    Guid.NewGuid(),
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
                    request.available,
                    request.sellerid);
                var res = await repository.AddAsync(vehicle, cancellationToken);
                if (res.IsFailure)
                    return res;
                return Result.Success(vehicle);
            }
            return Result.Failure(Error.NotNullValue);
        }
    }
}
