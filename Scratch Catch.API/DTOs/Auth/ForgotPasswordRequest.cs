namespace Scratch_Catch.API.DTOs.Auth;
public sealed record ForgotPaswordRequest (string OldEmail, string NewEmail, string NewPassword);
