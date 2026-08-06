namespace Scratch_Catch.Persistence.Specifications.MainDomain.Reports;
public class GetAllVehicleImagesSpecification : Specification<VehicleImage> {
    public GetAllVehicleImagesSpecification () : base() {
        Query.Where(r => r.Id != null)
            .Include(x => x.FrontFile)

            .Include(x => x.RearFile)

            .Include(x => x.NearSideFrontFile)

            .Include(x => x.NearSideRearFile)

            .Include(x => x.OffsideFrontFile)

            .Include(x => x.OffsideRearFile);
    }
}
