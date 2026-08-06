namespace Scratch_Catch.Domain.Entities.MainDomain;

public class VehicleImage : Entity<Guid> {
    public bool? FrontDamage { get; set; }
    public Guid? FrontFileId { get; private set; }
    public SystemFile FrontFile { get; private set; } = default!;
    public string? FrontDescription { get; set; }

    public bool? RearDamage { get; set; }
    public Guid? RearFileId { get; private set; }
    public SystemFile RearFile { get; private set; } = default!;
    public string? RearDescription { get; set; }

    public bool? NearSideFrontDamage { get; set; }
    public Guid? NearSideFrontFileId { get; private set; }
    public SystemFile NearSideFrontFile { get; private set; } = default!;
    public string? NearSideFrontDescription { get; set; }

    public bool? NearSideRearDamage { get; set; }
    public Guid? NearSideRearFileId { get; private set; }
    public SystemFile NearSideRearFile { get; private set; } = default!;
    public string? NearSideRearDescription { get; set; }

    public bool? OffsideFrontDamage { get; set; }
    public Guid? OffsideFrontFileId { get; private set; }
    public SystemFile OffsideFrontFile { get; private set; } = default!;
    public string? OffsideFrontDescription { get; set; }

    public bool? OffsideRearDamage { get; set; }
    public Guid? OffsideRearFileId { get; private set; }
    public SystemFile OffsideRearFile { get; private set; } = default!;
    public string? OffsideRearDescription { get; set; }

    public bool Before { get; private set; }

    public Guid SellerId { get; set; }

    private VehicleImage (Guid id) : base(id) { }

    private VehicleImage (
        Guid id,

        bool? frontDamage,
        Guid? frontFileId,
        string? frontDescription,

        bool? rearDamage,
        Guid? rearFileId,
        string? rearDescription,

        bool? nearSideFrontDamage,
        Guid? nearSideFrontFileId,
        string? nearSideFrontDescription,

        bool? nearSideRearDamage,
        Guid? nearSideRearFileId,
        string? nearSideRearDescription,

        bool? offsideFrontDamage,
        Guid? offsideFrontFileId,
        string? offsideFrontDescription,

        bool? offsideRearDamage,
        Guid? offsideRearFileId,
        string? offsideRearDescription,

        bool before,
        Guid sellerId
        ) : base(id) {
        FrontDamage = frontDamage;
        FrontFileId = frontFileId;
        FrontDescription = frontDescription;
        RearDamage = rearDamage;
        RearFileId = rearFileId;
        RearDescription = rearDescription;
        NearSideFrontDamage = nearSideFrontDamage;
        NearSideFrontFileId = nearSideFrontFileId;
        NearSideFrontDescription = nearSideFrontDescription;
        NearSideRearDamage = nearSideRearDamage;
        NearSideRearFileId = nearSideRearFileId;
        NearSideRearDescription = nearSideRearDescription;
        OffsideFrontDamage = offsideFrontDamage;
        OffsideFrontFileId = offsideFrontFileId;
        OffsideFrontDescription = offsideFrontDescription;
        OffsideRearDamage = offsideRearDamage;
        OffsideRearFileId = offsideRearFileId;
        OffsideRearDescription = offsideRearDescription;
        Before = before;
        SellerId = sellerId;
    }

    public static Result<VehicleImage> Create (
        Guid id,
        bool? frontDamage,
        Guid? frontFileId,
        string? frontDescription,

        bool? rearDamage,
        Guid? rearFileId,
        string? rearDescription,

        bool? nearSideFrontDamage,
        Guid? nearSideFrontFileId,
        string? nearSideFrontDescription,

        bool? nearSideRearDamage,
        Guid? nearSideRearFileId,
        string? nearSideRearDescription,

        bool? offsideFrontDamage,
        Guid? offsideFrontFileId,
        string? offsideFrontDescription,

        bool? offsideRearDamage,
        Guid? offsideRearFileId,
        string? offsideRearDescription,

        bool before,
        Guid sellerId) =>
        new VehicleImage(
            id,
            frontDamage,
            frontFileId,
            frontDescription,
            rearDamage,
            rearFileId,
            rearDescription,
            nearSideFrontDamage,
            nearSideFrontFileId,
            nearSideFrontDescription,
            nearSideRearDamage,
            nearSideRearFileId,
            nearSideRearDescription,
            offsideFrontDamage,
            offsideFrontFileId,
            offsideFrontDescription,
            offsideRearDamage,
            offsideRearFileId,
            offsideRearDescription,
            before,
            sellerId);
}