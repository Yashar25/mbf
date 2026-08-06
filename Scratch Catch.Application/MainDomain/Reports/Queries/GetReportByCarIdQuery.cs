namespace Scratch_Catch.Application.MainDomain.Reports.Queries;
public sealed record GetReportByCarIdQuery (
    string CarId,
    Guid SellerId) : IQuery<PagedResponse<IEnumerable<Report?>>>;
