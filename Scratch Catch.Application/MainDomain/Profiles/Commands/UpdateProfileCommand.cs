namespace Scratch_Catch.Application.MainDomain.Profiles.Commands;
public sealed record UpdateProfileCommand (string Email, string Subtime) : ICommand;