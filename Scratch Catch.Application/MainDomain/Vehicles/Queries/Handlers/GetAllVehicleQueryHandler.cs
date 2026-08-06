namespace Scratch_Catch.Application.MainDomain.Vehicles.Queries.Handlers;
internal class GetProfileByIdHandler (IVehicleRepository repository, IProfileRepository profileRepository) : IQueryHandler<GetAllVehicleQuery, PagedResponse<IEnumerable<Vehicle>>> {
    public async Task<Result<PagedResponse<IEnumerable<Vehicle>>>> Handle (GetAllVehicleQuery request, CancellationToken cancellationToken) {
        var Vehicles = await repository.GetAllVehicleAsync(request.sellerId, cancellationToken);
        if (Vehicles == null)
            return Result.Failure<PagedResponse<IEnumerable<Vehicle>>>(DomainErrors.Vehicle.VehicleNotFound);

        return Vehicles;
    }
}