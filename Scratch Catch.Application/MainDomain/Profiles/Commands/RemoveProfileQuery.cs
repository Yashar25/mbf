namespace Scratch_Catch.Application.MainDomain.Profiles.Commands;
public sealed record RemoveProfileQuery (string Email) : IQuery<object?>;
