namespace Scratch_Catch.API.DTOs.MainDomain.CarManagement {
    public sealed record AddCarDataRequest (
        string vin,
        string manufacturer,
        string make,
        string model,
        string modelYear,
        string vehicleType,
        string bodyClass,
        string engineCylinders,
        string plantCountry,
        string plantState,
        string vehicleProductionDate,
        string vehicleWeight,
        string plateNumber,
        string bodyColer,
        string description,
        string picUrl,
        int available);
}
