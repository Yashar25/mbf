namespace Scratch_Catch.Application.MainDomain.Profiles.Commands.Handlers;

internal class DeleteProfileCommandHandler (IProfileRepository repository) : ICommandHandler<DeleteProfileCommand> {
    public async Task<Result> Handle (DeleteProfileCommand request, CancellationToken cancellationToken) {

        var profile = await repository.GetAsync(request.id, cancellationToken);
        if (profile != null) {
            var res = await repository.DeleteAsync(profile, cancellationToken);
            if (res.IsFailure)
                return res;
        }
        return Result.Success();
    }
}
