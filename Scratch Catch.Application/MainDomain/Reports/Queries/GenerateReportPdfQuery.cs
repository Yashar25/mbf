namespace Scratch_Catch.Application.MainDomain.Reports.Queries;

public sealed record GenerateReportPdfQuery (string id, Guid sellerId, string fillepath) : IQuery<SystemFile>;