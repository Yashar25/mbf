namespace Scratch_Catch.Application.MainDomain.ImageProcessing.Commands.Handlers;
public class QueueImageProcessingCommandHandler (IImageRequestRepository repository) : IRequestHandler<QueueImageProcessingCommand, Result<string>> {
    public async Task<Result<string>> Handle (QueueImageProcessingCommand request, CancellationToken cancellationToken) {

        var path = Path.Combine(SystemFilesSettings.UploadPath, request.userId, SystemFilesSettings.AiResultPath, request.sysFile.id.ToString());

        if (!(Directory.Exists(path)))
            Directory.CreateDirectory(path);

        var imageRequest = ImageRequest.Create(Guid.Parse(request.sysFile.id), request.sysFile.Path, path);
        if (imageRequest.IsFailure)
            return Result.Failure<string>(imageRequest.Error);

        await repository.QueueImageRequestAsync(imageRequest.Value, cancellationToken);

        return Result.Success(request.sysFile.id);
    }
}

