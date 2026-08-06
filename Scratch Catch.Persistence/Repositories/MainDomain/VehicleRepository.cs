namespace Scratch_Catch.Persistence.Repositories.MainDomain;
public class VehicleRepository (IRepository<Vehicle, Guid> repository) : IVehicleRepository {
    public async Task<Result> AddAsync (Vehicle vehicle, CancellationToken cancellationToken = default) {
        try {
            await repository.AddAsync(vehicle, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<Vehicle?> GetAsync (string vin, Guid Sid, CancellationToken cancellationToken = default) =>
       await repository.FirstOrDefaultAsync(new GetVehicleByVinSpecification(vin, Sid), cancellationToken);

    public async Task<Result> UpdateAsync (Vehicle vehicle, CancellationToken cancellationToken = default) {
        try {
            await repository.UpdateAsync(vehicle, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<PagedResponse<IEnumerable<Vehicle?>>> GetAllVehicleAsync (Guid SellerId, CancellationToken cancellationToken = default) {
        var specification = new GetAllVehicleSpecification(SellerId);
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var Vehicles = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<Vehicle>>(Vehicles, totalItems);
    }

    public async Task<Result> DeleteAsync (string vinnumber, Guid SellerId, CancellationToken cancellationToken = default) {
        try {
            var vehicle = await repository.FirstOrDefaultAsync(new DeleteVehicleSpecification(vinnumber, SellerId), cancellationToken);

            if (vehicle == null) {
                return Result.Failure(new Error("Vehicle not found with the provided VIN."));
            }

            await repository.DeleteAsync(vehicle, cancellationToken);

            return Result.Success();
        }
        catch (Exception ex) {
            return Result.Failure(new Error(ex.Message));
        }
    }

    public async Task<Vehicle?> GetVehicleAsync (Guid vinnumber, Guid Sid, CancellationToken cancellationToken = default) =>
       await repository.FirstOrDefaultAsync(new GetVehicleSpecification(vinnumber, Sid), cancellationToken);

    public async Task<Vehicle?> GetVehicleByIdAsync (Guid id, Guid Sid, CancellationToken cancellationToken = default) =>
        await repository.FirstOrDefaultAsync(new GetVehicleByIdSpecification(id, Sid), cancellationToken);
}
