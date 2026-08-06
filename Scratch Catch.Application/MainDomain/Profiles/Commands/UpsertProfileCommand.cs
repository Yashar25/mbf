namespace Scratch_Catch.Application.MainDomain.Profiles.Commands;
public sealed record UpsertProfileCommand (
    string? FullName,
    string? Mobile,
    string Email,
    bool IsAdmin
    ) : ICommand;
