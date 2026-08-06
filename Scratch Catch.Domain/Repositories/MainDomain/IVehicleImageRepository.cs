namespace Scratch_Catch.Domain.Repositories.MainDomain;
public interface IVehicleImageRepository {
    Task<Result> AddAsync (VehicleImage image, CancellationToken cancellationToken = default);

    Task<PagedResponse<IEnumerable<VehicleImage?>>> GetAllVehicleImageAsync (CancellationToken cancellationToken);
}
