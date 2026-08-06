
namespace Scratch_Catch.Application.MainDomain.Profiles.Commands.Handlers;
internal class UpsertProfileCommandHandler (IProfileRepository repository) : ICommandHandler<UpsertProfileCommand> {
    public async Task<Result> Handle (UpsertProfileCommand request, CancellationToken cancellationToken) {
        {
            var profile = await repository.GetAsync(request.Email, cancellationToken);
            if (profile == null) {
                profile = Profile.Create(Guid.NewGuid(), request.FullName, request.Mobile, request.Email, request.IsAdmin);
                var res = await repository.AddAsync(profile, cancellationToken);
                if (res.IsFailure)
                    return res;
            } else {
                profile.Update(request.FullName, request.Mobile, request.Email, request.IsAdmin);
                var res = await repository.UpdateAsync(profile, cancellationToken);
                if (res.IsFailure)
                    return res;
            }
            return Result.Success();
        }
    }
}
