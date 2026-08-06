namespace Scratch_Catch.Persistence.Repositories.MainDomain;
public class VehicleImageRepository (IRepository<VehicleImage, Guid> repository) : IVehicleImageRepository {
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

    public async Task<Result> AddAsync (VehicleImage vehicle, CancellationToken cancellationToken = default) {
        try {
            await repository.AddAsync(vehicle, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }
    public async Task<PagedResponse<IEnumerable<VehicleImage?>>> GetAllVehicleImageAsync (CancellationToken cancellationToken = default) {
        var specification = new GetAllVehicleImagesSpecification();
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var images = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<VehicleImage>>(images, totalItems);
#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.
    }
}
