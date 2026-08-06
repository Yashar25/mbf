using System.Text.Json.Serialization;

namespace Scratch_Catch.Application.MainDomain.Reports.Queries.DTOs;

public class GetReportResponse {
    public string VehicleId { get; set; } = string.Empty;
    public VehicleDto Vehicle { get; set; } = null!;

    public string CustomerId { get; set; } = string.Empty;
    public CustomerDto Customer { get; set; } = null!;

    public string VehicleImageBefore { get; set; } = string.Empty;
    public VehicleImageDto BeforeImage { get; set; } = null!;

    public string VehicleImageAfter { get; set; } = string.Empty;
    public VehicleImageDto AfterImage { get; set; } = null!;

    public bool Rented { get; set; }
    public DateTime ReturnDate { get; set; } = DateTime.Now;

    public string Id { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [JsonIgnore]
    public string UpdatedAt { get; set; } = string.Empty;
}

public class VehicleDto {
    public string Vin { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ModelYear { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string BodyClass { get; set; } = string.Empty;
    public string EngineCylinders { get; set; } = string.Empty;
    public string PlantCountry { get; set; } = string.Empty;
    public string PlantState { get; set; } = string.Empty;
    public string VehicleProductionDate { get; set; } = string.Empty;
    public string VehicleWeight { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string BodyColer { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PicUrl { get; set; } = string.Empty;
    public int Available { get; set; }
    public string SellerId { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;

    [JsonIgnore]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonIgnore]
    public string UpdatedAt { get; set; } = string.Empty;
}

public class CustomerDto {
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string SellerId { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;

    [JsonIgnore]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonIgnore]
    public string UpdatedAt { get; set; } = string.Empty;
}

public class VehicleImageDto {
    public bool FrontDamage { get; set; }
    public string FrontFileId { get; set; } = string.Empty;
    public FileDto FrontFile { get; set; } = null!;
    public string FrontDescription { get; set; } = string.Empty;

    public bool RearDamage { get; set; }
    public string RearFileId { get; set; } = string.Empty;
    public FileDto RearFile { get; set; } = null!;
    public string RearDescription { get; set; } = string.Empty;

    public bool NearSideFrontDamage { get; set; }
    public string NearSideFrontFileId { get; set; } = string.Empty;
    public FileDto NearSideFrontFile { get; set; } = null!;
    public string NearSideFrontDescription { get; set; } = string.Empty;

    public bool NearSideRearDamage { get; set; }
    public string NearSideRearFileId { get; set; } = string.Empty;
    public FileDto NearSideRearFile { get; set; } = null!;
    public string NearSideRearDescription { get; set; } = string.Empty;

    public bool OffsideFrontDamage { get; set; }
    public string OffsideFrontFileId { get; set; } = string.Empty;
    public FileDto OffsideFrontFile { get; set; } = null!;
    public string OffsideFrontDescription { get; set; } = string.Empty;

    public bool OffsideRearDamage { get; set; }
    public string OffsideRearFileId { get; set; } = string.Empty;
    public FileDto OffsideRearFile { get; set; } = null!;
    public string OffsideRearDescription { get; set; } = string.Empty;


    public bool Before { get; set; }
    public string Id { get; set; } = string.Empty;

    [JsonIgnore]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonIgnore]
    public string UpdatedAt { get; set; } = string.Empty;
}

public class FileDto {
    public string FilePath { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string AiUrl { get; set; } = string.Empty;

    [JsonIgnore]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonIgnore]
    public string UpdatedAt { get; set; } = string.Empty;
}
