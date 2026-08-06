namespace Scratch_Catch.Persistence.Specifications.MainDomain.Vehicles;
internal class GetAllVehicleSpecification : Specification<Scratch_Catch.Domain.Entities.MainDomain.Vehicle> {
    public GetAllVehicleSpecification (Guid SellerId) {
        Query.Where(m => m.SellerId == SellerId);
    }
}
