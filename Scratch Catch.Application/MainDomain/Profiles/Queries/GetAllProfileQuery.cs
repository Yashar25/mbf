namespace Scratch_Catch.Application.MainDomain.Profiles.Queries;
public sealed record GetAllProfileQuery () : IQuery<PagedResponse<IEnumerable<Profile>>>;