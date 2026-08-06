namespace Scratch_Catch.Application.Abstractions.Email;

public interface IEmailPanel {
    Task<string> SendEmail (string Email, int code);
}
