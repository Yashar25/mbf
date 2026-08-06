namespace Scratch_Catch.Application.MainDomain.Reports.Queries.Handlers;
internal class GenerateReportPdfQueryHandler (IReportRepository repository, IVehicleService vehicleService) : IQueryHandler<GenerateReportPdfQuery, SystemFile> {
    public async Task<Result<SystemFile>> Handle (GenerateReportPdfQuery request, CancellationToken cancellationToken) {
        var report = await repository.GetByIdAsync(Guid.Parse(request.id), request.sellerId, cancellationToken);
        if (report == null)
            return Result.Failure<SystemFile>(DomainErrors.Report.ReportNotFound);

        return await vehicleService.GenerateReportPdfAsync(report, request.fillepath);
    }

}
