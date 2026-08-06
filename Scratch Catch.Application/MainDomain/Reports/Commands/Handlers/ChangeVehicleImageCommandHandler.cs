namespace Scratch_Catch.Application.MainDomain.Reports.Commands.Handlers;
internal class ChangeVehicleImageCommandHandler (IReportRepository repository) : ICommandHandler<ChangeVehicleImageCommand> {
    public async Task<Result> Handle (ChangeVehicleImageCommand request, CancellationToken cancellationToken) {
        var report = await repository.GetByIdAsync(request.ReportId, request.SellerId, cancellationToken);
        if (report == null)
            return Result.Failure<Report>(DomainErrors.Report.ReportNotFound);

        Guid? vehicleImageBefore = request.vehicleImageBefore.HasValue ? request.vehicleImageBefore : report.VehicleImageBefore;
        Guid? vehicleImageAfter = request.vehicleImageAfter.HasValue ? request.vehicleImageAfter : report.VehicleImageAfter;

        report.UpdateImage(vehicleImageBefore, vehicleImageAfter);

        var res = await repository.UpdateAsync(report, cancellationToken);

        return Result.Success(res);
    }
}
