namespace Scratch_Catch.Application.MainDomain.Reports.Queries.Handlers;
internal class GetAllReportQueryHandler (IReportRepository repository) : IQueryHandler<GetAllReportQuery, PagedResponse<IEnumerable<Report>>> {
    public async Task<Result<PagedResponse<IEnumerable<Report>>>> Handle (GetAllReportQuery request, CancellationToken cancellationToken) {
        var Reports = await repository.GetAllReportAsync(request.sellerId, cancellationToken);
        if (Reports == null)
            return Result.Failure<PagedResponse<IEnumerable<Report>>>(DomainErrors.Vehicle.VehicleNotFound);

        return Reports;
    }
}
