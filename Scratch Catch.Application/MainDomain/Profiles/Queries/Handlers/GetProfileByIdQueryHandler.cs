namespace Scratch_Catch.Application.MainDomain.Profiles.Queries.Handlers;
internal class GetProfileByIdQueryHandler (IProfileRepository repository) : IQueryHandler<GetProfileByIdQuery, Profile> {
    public async Task<Result<Profile>> Handle (GetProfileByIdQuery request, CancellationToken cancellationToken) {
        var profile = await repository.GetAsync(request.sellerEmail, cancellationToken);
        if (profile == null)
            return Result.Failure<Profile>(new Error("Profile Not Finde"));

        return profile;
    }
}