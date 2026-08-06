namespace Scratch_Catch.API.DTOs.MainDomain;
public class VehicleImageResponse {
    public Guid Id { get; set; }
    public FileDto FrontFile { get; set; } = default!;
    public FileDto RearFile { get; set; } = default!;
    public FileDto NearSideFrontFile { get; set; } = default!;
    public FileDto NearSideRearFile { get; set; } = default!;
    public FileDto OffsideFrontFile { get; set; } = default!;
    public FileDto OffsideRearFile { get; set; } = default!;

    public class FileDto {
        public Guid Id { get; set; }
        public string Url { get; set; } = default!;
    }
}
