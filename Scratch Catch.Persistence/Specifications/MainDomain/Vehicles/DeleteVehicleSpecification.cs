namespace Scratch_Catch.Persistence.Specifications.MainDomain.Vehicles;
internal class DeleteVehicleSpecification : Specification<Vehicle> {
    public DeleteVehicleSpecification (string vin, Guid Sid) {
        Query
            .Where(m => m.VIN == vin)
            .Where(m => m.SellerId == Sid);
    }
}
