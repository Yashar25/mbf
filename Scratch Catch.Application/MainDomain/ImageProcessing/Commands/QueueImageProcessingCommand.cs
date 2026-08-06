namespace Scratch_Catch.Application.MainDomain.ImageProcessing.Commands;
public record QueueImageProcessingCommand (SystemFileResponse sysFile, string userId) : IRequest<Result<string>>;

