namespace Scratch_Catch.Domain.Repositories.MainDomain;
public interface IProfileRepository {
    Task<Result> UpdateAsync (Profile profile, CancellationToken cancellationToken = default);
    Task<Result> AddAsync (Profile profile, CancellationToken cancellationToken = default);
    Task<Result> RemoveAsync (Profile profile, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync (Profile profile, CancellationToken cancellationToken = default);
    Task<Profile?> GetAsync (string Email, CancellationToken cancellationToken = default);
    Task<PagedResponse<IEnumerable<Profile?>>> GetAllProfileAsync (CancellationToken cancellationToken = default);

}
