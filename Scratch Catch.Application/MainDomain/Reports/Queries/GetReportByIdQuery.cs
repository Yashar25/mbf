namespace Scratch_Catch.Application.MainDomain.Reports.Queries;
public sealed record GetReportByIdQuery (string id, Guid sellerid) : IQuery<GetReportResponse>;
