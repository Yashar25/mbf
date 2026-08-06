namespace Scratch_Catch.API.DTOs.Auth;
public sealed record RegisterRequest (
    string Email,
    string Password,
    string FirstName,
    string LastName,
    bool IsAdmin = false
    );