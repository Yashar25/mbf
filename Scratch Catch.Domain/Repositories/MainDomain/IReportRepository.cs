namespace Scratch_Catch.Domain.Repositories.MainDomain;
public interface IReportRepository {
    Task<Result> AddAsync (Report report, CancellationToken ct = default);
    Task<Report?> GetByIdAsync (Guid id, Guid SellerId, CancellationToken ct = default);
    Task<PagedResponse<IEnumerable<Report?>>> GetByCarIdAsync (Guid id, Guid SellerId, CancellationToken ct = default);
    Task<PagedResponse<IEnumerable<Report?>>> GetByCustomerIdAsync (Guid id, Guid SellerId, CancellationToken ct = default);
    Task<PagedResponse<IEnumerable<Report?>>> GetAllReportAsync (Guid SellerId, CancellationToken ct = default);
    Task<Result> UpdateAsync (Report report, CancellationToken ct);
    Task<Result> DeleteAsync (string id, CancellationToken cancellationToken = default);

}