namespace Scratch_Catch.Persistence.Specifications.MainDomain.Reports;

internal class GetReportByIdSpecification : Specification<Report> {
    public GetReportByIdSpecification (Guid reportId, Guid sellerId) : base() {
        Query
            .Where(r => r.Id == reportId)
            .Where(r => r.SellerId == sellerId)
            .Include(r => r.Vehicle)
            .Include(r => r.Customer)
            .Include(r => r.BeforeImage)
                .ThenInclude(v => v.FrontFile)
            .Include(r => r.BeforeImage)
                .ThenInclude(v => v.RearFile)
            .Include(r => r.BeforeImage)
                .ThenInclude(v => v.NearSideFrontFile)
            .Include(r => r.BeforeImage)
                .ThenInclude(v => v.NearSideRearFile)
            .Include(r => r.BeforeImage)
                .ThenInclude(v => v.OffsideFrontFile)
            .Include(r => r.BeforeImage)
                .ThenInclude(v => v.OffsideRearFile)
            .Include(r => r.AfterImage)
                .ThenInclude(v => v.FrontFile)
            .Include(r => r.AfterImage)
                .ThenInclude(v => v.RearFile)
            .Include(r => r.AfterImage)
                .ThenInclude(v => v.NearSideFrontFile)
            .Include(r => r.AfterImage)
                .ThenInclude(v => v.NearSideRearFile)
            .Include(r => r.AfterImage)
                .ThenInclude(v => v.OffsideFrontFile)
            .Include(r => r.AfterImage)
                .ThenInclude(v => v.OffsideRearFile);
    }
}