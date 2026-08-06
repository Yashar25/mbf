namespace Scratch_Catch.Application.MainDomain.Vehicles.Queries.Handlers;

internal class GetVehicleQueryHandler (IVehicleRepository repository) : IQueryHandler<GetVehicleQuery, Vehicle> {
    public async Task<Result<Vehicle>> Handle (GetVehicleQuery request, CancellationToken cancellationToken) {

        var vehicle = await repository.GetAsync(request.vin, request.SId, cancellationToken);
        if (vehicle == null)
            return Result.Failure<Vehicle>(DomainErrors.Vehicle.VehicleNotFound);

        return vehicle;
    }
}