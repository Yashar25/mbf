namespace Scratch_Catch.API.DTOs.MainDomain.ReportManagement;
public class AddVehicleImageRequest {
    public Guid ReportId { get; set; }
    public Guid? VehicleImageBefore { get; set; }
    public Guid? VehicleImageAfter { get; set; }
}

