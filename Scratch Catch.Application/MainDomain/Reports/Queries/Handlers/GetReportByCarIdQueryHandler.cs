namespace Scratch_Catch.Application.MainDomain.Reports.Queries.Handlers;
internal class GetReportByCarIdQueryHandler (IReportRepository repository) : IQueryHandler<GetReportByCarIdQuery, PagedResponse<IEnumerable<Report?>>> {
    public async Task<Result<PagedResponse<IEnumerable<Report?>>>> Handle (GetReportByCarIdQuery request, CancellationToken cancellationToken) {
        var report = await repository.GetByCarIdAsync(Guid.Parse(request.CarId), request.SellerId, cancellationToken);
        if (report == null)
            return Result.Failure<PagedResponse<IEnumerable<Report?>>>(DomainErrors.Report.ReportNotFound);

        return report;
    }
}
