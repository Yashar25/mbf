namespace Scratch_Catch.Domain.Repositories.MainDomain;
public interface IVehicleRepository {
    Task<Result> AddAsync (Vehicle vehicle, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetAsync (string vinnumber, Guid Sid, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync (Vehicle vehicle, CancellationToken cancellationToken = default);
    Task<PagedResponse<IEnumerable<Vehicle?>>> GetAllVehicleAsync (Guid SellerId, CancellationToken cancellationToken = default);
    Task<Vehicle> GetVehicleAsync (Guid vinnumber, Guid Sid, CancellationToken cancellationToken = default);
    Task<Vehicle> GetVehicleByIdAsync (Guid vehicleid, Guid Sid, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync (string vinnumber, Guid Sid, CancellationToken cancellationToken = default);
}
