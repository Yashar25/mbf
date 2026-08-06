namespace Scratch_Catch.API.DTOs.Auth;
public sealed record ValidateCodeRequest (string Email, int Code);
