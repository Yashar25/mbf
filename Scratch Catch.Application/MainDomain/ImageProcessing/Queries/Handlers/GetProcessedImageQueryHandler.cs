namespace Scratch_Catch.Application.MainDomain.ImageProcessing.Queries.Handlers;
internal class GetProcessedImageQueryHandler () : IRequestHandler<GetProcessedImageQuery, Result<string>> {
    public Task<Result<string>> Handle (GetProcessedImageQuery request, CancellationToken cancellationToken) {
        var filePath = Path.Combine(SystemFilesSettings.UploadPath, request.userid, SystemFilesSettings.AiResultPath, request.Guid, "detected.jpg");
        if (!File.Exists(filePath))
            return Task.FromResult(Result.Failure<string>(DomainErrors.ImageRequest.NotFound));

        return Task.FromResult(Result.Success(filePath));
    }
}
