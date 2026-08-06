namespace Scratch_Catch.API.DTOs.MainDomain;
public class VehicleImageRequest {
    public bool? FrontDamage { get; set; }
    public string? FrontFileId { get; set; }
    public string? FrontDescription { get; set; }

    public bool? RearDamage { get; set; }
    public string? RearFileId { get; set; }
    public string? RearDescription { get; set; }

    public bool? NearSideFrontDamage { get; set; }
    public string? NearSideFrontFileId { get; set; }
    public string? NearSideFrontDescription { get; set; }

    public bool? NearSideRearDamage { get; set; }
    public string? NearSideRearFileId { get; set; }
    public string? NearSideRearDescription { get; set; }

    public bool? OffsideFrontDamage { get; set; }
    public string? OffsideFrontFileId { get; set; }
    public string? OffsideFrontDescription { get; set; }

    public bool? OffsideRearDamage { get; set; }
    public string? OffsideRearFileId { get; set; }
    public string? OffsideRearDescription { get; set; }

    public required bool before { get; set; }
}
