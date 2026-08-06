namespace Scratch_Catch.API.DTOs.MainDomain.ReportManagement;
public class CreateReportRequest {
    public Guid VehicleId { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool Rented { get; set; }
    public Guid? VehicleImageBefore { get; set; }
    public Guid? VehicleImageAfter { get; set; }

}