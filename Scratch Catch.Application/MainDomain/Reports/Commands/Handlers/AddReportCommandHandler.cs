namespace Scratch_Catch.Application.MainDomain.Reports.Commands.Handlers;

public sealed class AddReportCommandHandler (IReportRepository repository, IVehicleRepository vehicleRepository) : ICommandHandler<AddReportCommand> {

    public async Task<Result> Handle (AddReportCommand request, CancellationToken cancellationToken) {
        var vehicle = await vehicleRepository.GetVehicleAsync(request.VehicleId, request.sellerId, cancellationToken);
        if (vehicle.Available == 0) {
            var report = Report.Create(
                Guid.NewGuid(),
                request.VehicleId,
                request.CustomerId,
                request.ReturnDate,
                request.Rented,
                request.sellerId,
                request.vehicleImageBefore,
                request.vehicleImageAfter
);

            var res = await repository.AddAsync(report, cancellationToken);
            if (res.IsFailure)
                return res;
            vehicle.AvailableUpdate(1);
            await vehicleRepository.UpdateAsync(vehicle, cancellationToken);

            return Result.Success(report);
        }
        return Result.Failure(DomainErrors.Report.VehicleNotAvailable);

    }
}