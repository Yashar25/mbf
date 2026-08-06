namespace Scratch_Catch.Application.MainDomain.ImageProcessing.Queries.Handlers;
internal class GetImageStatusQueryHandler (IImageRequestRepository repository) : IRequestHandler<GetImageStatusQuery, Result<ImageStatusDto>> {
    public async Task<Result<ImageStatusDto>> Handle (GetImageStatusQuery request, CancellationToken cancellationToken) {
        var status = await repository.GetStatusAsync(request.RequestId, cancellationToken);
        if (status == null)
            return Result.Failure<ImageStatusDto>(DomainErrors.ImageRequest.NotFound);

        var download = await repository.GetDownloadLinkAsync(request.RequestId, cancellationToken);
        var error = await repository.GetErrorAsync(request.RequestId, cancellationToken);

#pragma warning disable CS8601 // Possible null reference assignment.
        return Result.Success(new ImageStatusDto {
            Status = status,
            DownloadLink = download,
            ErrorMessage = error
        });
#pragma warning restore CS8601 // Possible null reference assignment.
    }
}

