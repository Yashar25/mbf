namespace Scratch_Catch.Application.Abstractions.VehicleService {
    public interface IVehicleService {
        Task<Result<Vehicle>> GetVehicleDataByVINAsync (string vin);
        Task<Result<SystemFile>> GenerateReportPdfAsync (Report report, string path);
    }
}
