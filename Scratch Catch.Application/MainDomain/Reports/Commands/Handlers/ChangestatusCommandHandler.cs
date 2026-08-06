namespace Scratch_Catch.Application.MainDomain.Reports.Commands.Handlers;
internal class ChangestatusCommandHandler (IReportRepository repository, IVehicleRepository vehicleRepository) : ICommandHandler<ChangestatusCommand> {
    public async Task<Result> Handle (ChangestatusCommand request, CancellationToken cancellationToken) {
        var report = await repository.GetByIdAsync(Guid.Parse(request.id), request.sellerId, cancellationToken);
        if (report == null)
            return Result.Failure<Report>(DomainErrors.Report.ReportNotFound);

        report.ChangeStatus(!report.Rented);
        var vehicle = await vehicleRepository.GetVehicleAsync(report.VehicleId, request.sellerId, cancellationToken);

        vehicle.AvailableUpdate(1 - vehicle.Available);

        await vehicleRepository.UpdateAsync(vehicle, cancellationToken);

        var res = await repository.UpdateAsync(report, cancellationToken);

        return Result.Success(res);
    }
}
