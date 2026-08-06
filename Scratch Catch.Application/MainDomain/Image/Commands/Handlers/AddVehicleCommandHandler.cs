namespace Scratch_Catch.Application.MainDomain.Image.Commands.Handlers;
public class AddVehicleImageCommandHandler (IVehicleImageRepository repository) : ICommandHandler<AddVehicleImageCommand> {
    public async Task<Result> Handle (AddVehicleImageCommand request, CancellationToken cancellationToken) {
        var image = VehicleImage.Create(
            Guid.NewGuid(),
            request.FrontDamage,
            string.IsNullOrWhiteSpace(request.FrontFileId) ? null : Guid.Parse(request.FrontFileId),
            request.FrontDescription,

            request.RearDamage,
            string.IsNullOrWhiteSpace(request.RearFileId) ? null : Guid.Parse(request.RearFileId),
            request.RearDescription,

            request.NearSideFrontDamage,
            string.IsNullOrWhiteSpace(request.NearSideFrontFileId) ? null : Guid.Parse(request.NearSideFrontFileId),
            request.NearSideFrontDescription,

            request.NearSideRearDamage,
            string.IsNullOrWhiteSpace(request.NearSideRearFileId) ? null : Guid.Parse(request.NearSideRearFileId),
            request.NearSideRearDescription,

            request.OffsideFrontDamage,
            string.IsNullOrWhiteSpace(request.OffsideFrontFileId) ? null : Guid.Parse(request.OffsideFrontFileId),
            request.OffsideFrontDescription,

            request.OffsideRearDamage,
            string.IsNullOrWhiteSpace(request.OffsideRearFileId) ? null : Guid.Parse(request.OffsideRearFileId),
            request.OffsideRearDescription,

            request.before,
            request.userid);

        var res = await repository.AddAsync(image.Value, cancellationToken);
        if (res.IsFailure)
            return res;
        return Result.Success(image.Value);
    }
}

