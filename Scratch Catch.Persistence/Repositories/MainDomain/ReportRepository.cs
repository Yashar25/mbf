namespace Scratch_Catch.Persistence.Repositories.MainDomain;
public class ReportRepository (IRepository<Report, Guid> repository) : IReportRepository {
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

    public async Task<Result> AddAsync (Report report, CancellationToken cancellationToken) {
        try {
            await repository.AddAsync(report, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }
    }

    public async Task<Result> UpdateAsync (Report report, CancellationToken cancellationToken) {
        try {
            await repository.UpdateAsync(report, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }
    }

    public async Task<Result> DeleteAsync (string id, CancellationToken cancellationToken = default) {
        try {
            var vehicle = await repository.FirstOrDefaultAsync(new DeleteRepotSpecification(Guid.Parse(id)), cancellationToken);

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


    public async Task<Report?> GetByIdAsync (Guid id, Guid sellerid, CancellationToken cancellationToken = default) =>
         await repository.FirstOrDefaultAsync(new GetReportByIdSpecification(id, sellerid), cancellationToken);

    public async Task<PagedResponse<IEnumerable<Report?>>> GetByCarIdAsync (Guid CarId, Guid sellerid, CancellationToken cancellationToken = default) {
        var specification = new GetReportByCarIdSpecification(CarId, sellerid);
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var Reports = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<Report>>(Reports, totalItems);
    }

    public async Task<PagedResponse<IEnumerable<Report?>>> GetByCustomerIdAsync (Guid CustomerId, Guid sellerid, CancellationToken cancellationToken = default) {
        var specification = new GetReportByCustomerIdSpecification(CustomerId, sellerid);
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var Reports = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<Report>>(Reports, totalItems);
    }

    public async Task<PagedResponse<IEnumerable<Report?>>> GetAllReportAsync (Guid sellerid, CancellationToken cancellationToken = default) {
        var specification = new GetAllReportsSpecification(sellerid);
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var Reports = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<Report?>>(Reports, totalItems);
    }
#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.

}