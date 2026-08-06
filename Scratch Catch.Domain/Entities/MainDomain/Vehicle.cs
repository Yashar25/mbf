namespace Scratch_Catch.Domain.Entities.MainDomain;
public class Vehicle : Entity<Guid> {

    public string VIN { get; private set; }
    public string Manufacturer { get; private set; }
    public string Make { get; private set; }
    public string Model { get; private set; }
    public string ModelYear { get; private set; }
    public string VehicleType { get; private set; }
    public string BodyClass { get; private set; }
    public string EngineCylinders { get; private set; }
    public string PlantCountry { get; private set; }
    public string PlantState { get; private set; }
    public string VehicleProductionDate { get; private set; }
    public string VehicleWeight { get; private set; }
    public string? PlateNumber { get; private set; }
    public string? BodyColer { get; private set; }
    public string? Description { get; private set; }
    public string? PicUrl { get; private set; }
    public int Available { get; private set; }
    public Guid? SellerId { get; private set; }

    private Vehicle (Guid id) : base(id) { }

    private Vehicle (
        Guid id,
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
        string? plateNumber,
        string? bodyColer,
        string? description,
        string? picUrl,
        int available,
        Guid? sellerId) : this(id) {

        VIN = vin;
        Make = make;
        Manufacturer = manufacturer;
        Model = model;
        ModelYear = modelYear;
        VehicleType = vehicleType;
        BodyClass = bodyClass;
        EngineCylinders = engineCylinders;
        PlantCountry = plantCountry;
        PlantState = plantState;
        VehicleProductionDate = vehicleProductionDate;
        VehicleWeight = vehicleWeight;
        PlateNumber = plateNumber;
        BodyColer = bodyColer;
        Description = description;
        PicUrl = picUrl;
        Available = available;
        SellerId = sellerId;
    }

    public static Vehicle Create (
        Guid id,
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
        string? plateNumber,
        string? bodyColer,
        string? description,
        string? picUrl,
        int available,
        Guid? sellerId) =>
        new(
            id,
            vin,
            manufacturer,
            make,
            model,
            modelYear,
            vehicleType,
            bodyClass,
            engineCylinders,
            plantCountry,
            plantState,
            vehicleProductionDate,
            vehicleWeight,
            plateNumber,
            bodyColer,
            description,
            picUrl,
            available,
            sellerId);
#pragma warning disable CS8601 // Possible null reference assignment.

    public void Update (
        string? vin,
        string? manufacturer,
        string? make,
        string? model,
        string? modelYear,
        string? vehicleType,
        string? bodyClass,
        string? engineCylinders,
        string? plantCountry,
        string? plantState,
        string? vehicleProductionDate,
        string? vehicleWeight,
        string? plateNumber,
        string? bodyColer,
        string? description,
        string? picUrl,
        int available) {
        VIN = vin;
        Make = make;
        Manufacturer = manufacturer;
        Model = model;
        ModelYear = modelYear;
        VehicleType = vehicleType;
        BodyClass = bodyClass;
        EngineCylinders = engineCylinders;
        PlantCountry = plantCountry;
        PlantState = plantState;
        VehicleProductionDate = vehicleProductionDate;
        VehicleWeight = vehicleWeight;
        PlateNumber = plateNumber;
        BodyColer = bodyColer;
        Description = description;
        PicUrl = picUrl;
        Available = available;
    }
#pragma warning restore CS8601 // Possible null reference assignment.

    public void AvailableUpdate (int available) {
        Available = available;
    }
}
