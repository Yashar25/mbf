namespace Scratch_Catch.Persistence.Specifications.MainDomain.Vehicles;
internal class GetVehicleByVinSpecification : Specification<Vehicle> {
    public GetVehicleByVinSpecification (string Vin, Guid Sid) {
        Query
            .Where(m => m.VIN == Vin)
            .Where(m => m.SellerId == Sid);
    }
}
