namespace Scratch_Catch.Domain.Repositories.MainDomain;
public interface IImageRequestRepository {
    Task QueueImageRequestAsync (ImageRequest request, CancellationToken cancellationToken);
    Task<string?> GetStatusAsync (string requestId, CancellationToken cancellationToken);
    Task<string?> GetDownloadLinkAsync (string requestId, CancellationToken cancellationToken);
    Task<string?> GetErrorAsync (string requestId, CancellationToken cancellationToken);
}