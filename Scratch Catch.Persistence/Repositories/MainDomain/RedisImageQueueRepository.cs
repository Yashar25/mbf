using StackExchange.Redis;

namespace Scratch_Catch.Persistence.Repositories.MainDomain;
public class ImageRequestRepository : IImageRequestRepository {
    private static readonly ConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    static ImageRequestRepository () {
        _redis = ConnectionMultiplexer.Connect(DBSettings.RedisConfigs.ConnectionString);
    }

    public ImageRequestRepository () {
        _db = _redis.GetDatabase();
    }

    public async Task QueueImageRequestAsync (ImageRequest request, CancellationToken cancellationToken) {
        ArgumentNullException.ThrowIfNull(request);

        var message = JsonSerializer.Serialize(new { Guid = request.Id, request.InputPath, request.OutputDir });
        var pushTask = _db.ListLeftPushAsync("image_queue", message);
        var setTask = _db.StringSetAsync($"status:{request.Id}", request.Status);

        await Task.WhenAll(pushTask, setTask);
    }

    public async Task<string?> GetStatusAsync (string requestId, CancellationToken cancellationToken) =>
        await _db.StringGetAsync($"status:{requestId}") is var status && !status.IsNullOrEmpty ? status.ToString() : null;

    public async Task<string?> GetDownloadLinkAsync (string requestId, CancellationToken cancellationToken) =>
        await _db.StringGetAsync($"download:{requestId}") is var download && !download.IsNullOrEmpty ? download.ToString() : null;

    public async Task<string?> GetErrorAsync (string requestId, CancellationToken cancellationToken) =>
        await _db.StringGetAsync($"error:{requestId}") is var error && !error.IsNullOrEmpty ? error.ToString() : null;
}