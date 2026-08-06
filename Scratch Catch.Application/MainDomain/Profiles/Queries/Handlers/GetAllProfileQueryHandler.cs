namespace Scratch_Catch.Application.MainDomain.Profiles.Queries.Handlers;

public class GetAllProfileQueryHandler (IProfileRepository repository) : IQueryHandler<GetAllProfileQuery, PagedResponse<IEnumerable<Profile>>> {
    public async Task<Result<PagedResponse<IEnumerable<Profile>>>> Handle (GetAllProfileQuery request, CancellationToken cancellationToken) {
        var profile = await repository.GetAllProfileAsync(cancellationToken);
        if (profile == null)
            return Result.Failure<PagedResponse<IEnumerable<Profile>>>(DomainErrors.Profile.ProfileNotFound);

        return profile;
    }
}