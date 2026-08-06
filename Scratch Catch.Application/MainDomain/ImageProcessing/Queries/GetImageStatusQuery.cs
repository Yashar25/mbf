namespace Scratch_Catch.Application.MainDomain.ImageProcessing.Queries;
public record GetImageStatusQuery (string RequestId) : IRequest<Result<ImageStatusDto>>;

public class ImageStatusDto {
    public string Status { get; init; }
    public string DownloadLink { get; init; }
    public string ErrorMessage { get; init; }
}
