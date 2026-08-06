namespace Scratch_Catch.Persistence.Repositories.MainDomain;
public class ProfileRepository (IRepository<Profile, Guid> repository) : IProfileRepository {
    public async Task<Result> AddAsync (Profile profile, CancellationToken cancellationToken = default) {
        try {
            await repository.AddAsync(profile, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<Profile?> GetAsync (string Email, CancellationToken cancellationToken = default) =>
       await repository.FirstOrDefaultAsync(new GetProfileByEmailSpecification(Email), cancellationToken);

    public async Task<Result> RemoveAsync (Profile profile, CancellationToken cancellationToken = default) {
        try {
            await repository.DeleteAsync(profile, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<Result> UpdateAsync (Profile profile, CancellationToken cancellationToken = default) {
        try {
            await repository.UpdateAsync(profile, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<Result> DeleteAsync (Profile profile, CancellationToken cancellationToken = default) {
        try {
            await repository.DeleteAsync(profile, cancellationToken);
            return Result.Success();
        }
        catch (Exception ex) {

            return Result.Failure(new Error(ex.Message));
        }

    }

    public async Task<PagedResponse<IEnumerable<Profile?>>> GetAllProfileAsync (CancellationToken cancellationToken = default) {
        var specification = new GetAllProfileSpecification();
        var totalItems = await repository.CountAsync(specification, cancellationToken);
        var Profiles = await repository.ListAsync(specification, cancellationToken);

        return new PagedResponse<IEnumerable<Profile?>>(Profiles, totalItems);
    }
}
