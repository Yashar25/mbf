namespace Scratch_Catch.API.DTOs.MainDomain.ReportManagement {
    public class ReportResponse {
        public Guid Id { get; set; }
        public Guid VehicleId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime? ReturnDate { get; set; }

        public Dictionary<ReportImageType, string> ImageUrls { get; set; } = [];
    }
}
