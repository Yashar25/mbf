
namespace Scratch_Catch.Application.MainDomain.Profiles.Commands.Handlers;
internal class RemoveProfileQueryHandler (IProfileRepository repository) : IQueryHandler<RemoveProfileQuery, object?> {
    public async Task<Result<object?>> Handle (RemoveProfileQuery request, CancellationToken cancellationToken) {
        {
            var profile = await repository.GetAsync(request.Email, cancellationToken);
            if (profile != null) {
                var res = await repository.RemoveAsync(profile, cancellationToken);
                if (res.IsFailure)
                    return res;
            }
            return Result.Success();
        }
    }
}
