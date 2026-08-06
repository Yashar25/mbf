namespace Scratch_Catch.Application.Abstractions.Pools;

public interface IEmailPool {
    Task<bool> AddCode (string Email, int code);
    Task<bool> AddDate (string Email, DateTime dateTime);
    Task<bool> RemoveCode (string Email);
    Task<bool> RemoveDate (string Email);
    Task<int?> GetCode (string Email);
    Task<DateTime?> GetDate (string Email);
}
