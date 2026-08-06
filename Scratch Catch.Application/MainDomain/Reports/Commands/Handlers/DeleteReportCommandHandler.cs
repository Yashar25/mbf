namespace Scratch_Catch.Application.MainDomain.Reports.Commands.Handlers;
public class DeleteReportCommandHandler (IReportRepository repository, IVehicleRepository vehicleRepository, ISystemFileRepository systemFileRepository) : ICommandHandler<DeleteReportCommand> {
    public async Task<Result> Handle (DeleteReportCommand request, CancellationToken cancellationToken) {

        if (request.reportId != null) {
            var report = await repository.GetByIdAsync(Guid.Parse(request.reportId), request.selid);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var vehicle = await vehicleRepository.GetVehicleByIdAsync(report.VehicleId, request.selid, cancellationToken);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            vehicle.AvailableUpdate(0);
            var statu = await vehicleRepository.UpdateAsync(vehicle, cancellationToken);

            if (statu.IsFailure)
                return statu;

            foreach (var file in GetAllFilesFromVehicleImage(report.BeforeImage)) {
                if (file is not null) {
                    await systemFileRepository.RemoveAsync(file, cancellationToken);

                    if (File.Exists(file.FilePath))
                        File.Delete(file.FilePath);
                }
            }

            foreach (var file in GetAllFilesFromVehicleImage(report.AfterImage)) {
                if (file is not null) {
                    await systemFileRepository.RemoveAsync(file, cancellationToken);

                    if (File.Exists(file.FilePath))
                        File.Delete(file.FilePath);
                }
            }

            var res = await repository.DeleteAsync(request.reportId, cancellationToken);
            if (res.IsFailure)
                return res;
        } else {
            return Result.Failure(Error.NotNullValue);
        }
        return Result.Success();
    }

    private IEnumerable<SystemFile?> GetAllFilesFromVehicleImage (VehicleImage? vehicleImage) {
        if (vehicleImage is null)
            yield break;

        yield return vehicleImage.FrontFile;
        yield return vehicleImage.RearFile;
        yield return vehicleImage.NearSideFrontFile;
        yield return vehicleImage.NearSideRearFile;
        yield return vehicleImage.OffsideFrontFile;
        yield return vehicleImage.OffsideRearFile;
    }

}