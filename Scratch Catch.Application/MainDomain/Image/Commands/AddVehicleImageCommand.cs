namespace Scratch_Catch.Application.MainDomain.Image.Commands;
public sealed record AddVehicleImageCommand (
    bool? FrontDamage,
    string? FrontFileId,
    string? FrontDescription,

    bool? RearDamage,
    string? RearFileId,
    string? RearDescription,

    bool? NearSideFrontDamage,
    string? NearSideFrontFileId,
    string? NearSideFrontDescription,

    bool? NearSideRearDamage,
    string? NearSideRearFileId,
    string? NearSideRearDescription,

    bool? OffsideFrontDamage,
    string? OffsideFrontFileId,
    string? OffsideFrontDescription,

    bool? OffsideRearDamage,
    string? OffsideRearFileId,
    string? OffsideRearDescription,

    bool before,
    Guid userid
    ) : ICommand;