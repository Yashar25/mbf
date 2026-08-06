namespace Scratch_Catch.Application.MainDomain.Customers.Commands.Handlers;
public class DeleteCustomerCommandHandler (ICustomerRepository repository, IReportRepository reportRepository, IVehicleRepository vehicleRepository, ISender sender) : ICommandHandler<DeleteCustomerCommand> {
    public async Task<Result> Handle (DeleteCustomerCommand request, CancellationToken cancellationToken) {
        var VehicleIds = new List<Guid>();

        if (request.customerId != null) {
            var report = await reportRepository.GetByCustomerIdAsync(Guid.Parse(request.customerId), request.Sid);
            foreach (var rep in report.List) {
                if (rep is null)
                    continue;

                VehicleIds.Add(rep.VehicleId);

                var del = await sender.Send(
                    new DeleteReportCommand(rep.Id.ToString(), request.Sid),
                    cancellationToken);

                if (del.IsFailure)
                    return del;
            }

            foreach (var vehicleId in VehicleIds) {
                if (vehicleId.ToString().Length < 0)
                    continue;

                var vehicle = await vehicleRepository.GetVehicleByIdAsync(vehicleId, request.Sid);
                vehicle.AvailableUpdate(0);
                var statu = await vehicleRepository.UpdateAsync(vehicle);

                if (statu.IsFailure)
                    return statu;
            }

            var res = await repository.DeleteAsync(Guid.Parse(request.customerId), request.Sid);
            if (res.IsFailure)
                return res;
        } else {
            return Result.Failure(Error.NotNullValue);
        }
        return Result.Success();
    }
}