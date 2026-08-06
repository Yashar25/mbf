namespace Scratch_Catch.Application.MainDomain.Reports.Commands.Handlers;
public class UpdateReportCommandHandler (IReportRepository repository, ISender sender) : ICommandHandler<UpdateReportCommand> {
    public async Task<Result> Handle (UpdateReportCommand request, CancellationToken cancellationToken) {

        var report = await repository.GetByIdAsync(Guid.Parse(request.reportId), request.SellerId, cancellationToken);
        if (report == null)
            return Result.Failure(DomainErrors.CustomerEr.CustomerNotFound);

        report.Update(
            request.VehicleId,
            request.CustomerId,
            request.ReturnDate,
            request.Rented,
            request.VehicleImageBefore,
            request.VehicleImageAfter
            );
        var res = await repository.UpdateAsync(report, cancellationToken);
        if (res.IsFailure)
            return Result.Failure(res.Error);


        return Result.Success(report);
    }
}