namespace Scratch_Catch.Application.MainDomain.Reports.Commands;
public sealed record ChangestatusCommand (string id, Guid sellerId) : ICommand;
