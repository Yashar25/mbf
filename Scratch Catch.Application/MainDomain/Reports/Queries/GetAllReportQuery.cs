namespace Scratch_Catch.Application.MainDomain.Reports.Queries;
public sealed record GetAllReportQuery (Guid sellerId) : IQuery<PagedResponse<IEnumerable<Report>>>;
