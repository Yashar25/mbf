namespace Scratch_Catch.Domain.Entities.MainDomain;
public class ImageRequest : Entity<Guid> {
    public string InputPath { get; private set; }
    public string OutputDir { get; private set; }
    public string Status { get; private set; } = "queued";

    private ImageRequest (Guid id) : base(id) { }

    private ImageRequest (Guid id, string inputPath, string outputDir) : base(id) {
        InputPath = inputPath;
        OutputDir = outputDir;
    }

    public static Result<ImageRequest> Create (Guid id, string inputPath, string outputDir) {
        return new ImageRequest(id, inputPath, outputDir);
    }
}
