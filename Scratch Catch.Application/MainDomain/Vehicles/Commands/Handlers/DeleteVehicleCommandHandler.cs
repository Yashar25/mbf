namespace Scratch_Catch.Application.MainDomain.Vehicles.Commands.Handlers;
public class DeleteVehicleCommandHandler (IVehicleRepository repository, IReportRepository reportRepository, ISender sender) : ICommandHandler<DeleteVehicleCommand> {
    public async Task<Result> Handle (DeleteVehicleCommand request, CancellationToken cancellationToken) {

        if (request.vin != null) {
            var veh = await repository.GetAsync(request.vin, request.sellerid);
            if (veh?.Id.ToString().Length > 0) {


                var report = await reportRepository.GetByCarIdAsync(veh.Id, request.sellerid);
                foreach (var rep in report.List) {
                    if (rep is null)
                        continue;

                    var del = await sender.Send(new DeleteReportCommand(rep.Id.ToString(), request.sellerid));

                    if (del.IsFailure)
                        return del;
                }

                var res = await repository.DeleteAsync(request.vin, request.sellerid, cancellationToken);
                if (res.IsFailure)
                    return res;

            } else {
                return Result.Failure(Error.NotNullValue);
            }
        } else {
            return Result.Failure(Error.NotNullValue);
        }
        return Result.Success();
    }
}
