namespace Scratch_Catch.Persistence.Specifications.MainDomain.Vehicles;
internal class GetVehicleSpecification : Specification<Vehicle> {
    public GetVehicleSpecification (Guid id, Guid Sid) {
        Query
            .Where(m => m.Id == id)
            .Where(m => m.SellerId == Sid);
    }
}
