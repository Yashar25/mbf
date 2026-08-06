namespace Scratch_Catch.Application.MainDomain.Profiles.Queries;
public sealed record GetProfileByIdQuery (string sellerEmail) : IQuery<Profile>;