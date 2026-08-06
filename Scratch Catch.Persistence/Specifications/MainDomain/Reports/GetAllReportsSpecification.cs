namespace Scratch_Catch.Persistence.Specifications.MainDomain.Reports;
internal class GetAllReportsSpecification : Specification<Domain.Entities.MainDomain.Report> {
    public GetAllReportsSpecification (Guid sellerid) {
        Query.Where(r => r.SellerId == sellerid);
    }
}
