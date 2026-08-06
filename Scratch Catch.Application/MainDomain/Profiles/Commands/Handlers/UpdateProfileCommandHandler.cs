namespace Scratch_Catch.Application.MainDomain.Profiles.Commands.Handlers;
public class UpdateProfileCommandHandler (IProfileRepository profileRepository) : ICommandHandler<UpdateProfileCommand> {
    public async Task<Result> Handle (UpdateProfileCommand request, CancellationToken cancellationToken) {
        var Profile = await profileRepository.GetAsync(request.Email, cancellationToken);
        if (Profile == null)
            return Result.Failure(DomainErrors.Profile.ProfileNotFound);

        var now = DateTime.UtcNow;
        try {
            var EndSubDate = DateTime.Now;

            if (request.Subtime == "monthly") {
                EndSubDate = now.AddMonths(1);
                Profile.UpgradeSubs(request.Subtime, now, EndSubDate);

            } else if (request.Subtime == "annual") {
                EndSubDate = DateTime.MaxValue;

                Profile.UpgradeSubs(request.Subtime, now, EndSubDate);
            }

            //else (request.Subtime == "unknown") {


            await profileRepository.UpdateAsync(Profile, cancellationToken);

            return Result.Success(Profile);
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message.ToString()));
        }


    }
}