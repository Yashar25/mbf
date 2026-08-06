namespace Scratch_Catch.Persistence.Specifications.MainDomain.Vehicles;
internal class GetVehicleByIdSpecification : Specification<Vehicle> {
    public GetVehicleByIdSpecification (Guid id, Guid Sid) {
        Query
            .Where(m => m.Id == id)
            .Where(m => m.SellerId == Sid);
    }
}
