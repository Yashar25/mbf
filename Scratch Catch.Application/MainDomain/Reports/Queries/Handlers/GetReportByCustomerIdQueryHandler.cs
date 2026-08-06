namespace Scratch_Catch.Application.MainDomain.Reports.Queries.Handlers;
internal class GetReportByCustomerIdQueryHandler (IReportRepository repository) : IQueryHandler<GetReportByCustomerIdQuery, PagedResponse<IEnumerable<Report?>>> {
    public async Task<Result<PagedResponse<IEnumerable<Report?>>>> Handle (GetReportByCustomerIdQuery request, CancellationToken cancellationToken) {
        var report = await repository.GetByCustomerIdAsync(Guid.Parse(request.CustomerId), request.Sellerid, cancellationToken);
        if (report == null)
            return Result.Failure<PagedResponse<IEnumerable<Report?>>>(DomainErrors.Report.ReportNotFound);

        return report;
    }
}
