namespace Scratch_Catch.Application.MainDomain.Reports.Queries;
public sealed record GetReportByCustomerIdQuery (
    string CustomerId,
    Guid Sellerid) : IQuery<PagedResponse<IEnumerable<Report?>>>;
