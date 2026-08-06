namespace Scratch_Catch.Application.MainDomain.ImageProcessing.Queries;

public record GetProcessedImageQuery (string Guid, string userid) : IRequest<Result<string>>;
