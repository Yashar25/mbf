namespace Scratch_Catch.Application.MainDomain.Reports.Commands;
public sealed record DeleteReportCommand (string reportId, Guid selid) : ICommand;
