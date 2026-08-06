using StackExchange.Redis;

namespace Scratch_Catch.Persistence.Pools;
internal class EmailPool : IEmailPool {
    private readonly ConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    public EmailPool () {
        _redis = ConnectionMultiplexer.Connect(DBSettings.RedisConfigs.ConnectionString);
        _db = _redis.GetDatabase();
    }

    public async Task<bool> AddCode (string phoneNumber, int code) =>
        await _db.HashSetAsync(DBSettings.RedisConfigs.EmailPoolKey, phoneNumber, code);

    public async Task<bool> AddDate (string phoneNumber, DateTime dateTime) =>
        await _db.HashSetAsync(DBSettings.RedisConfigs.EmailDateKey, phoneNumber, dateTime.ToString());

    public async Task<int?> GetCode (string phoneNumber) {
        var res = await _db.HashGetAsync(DBSettings.RedisConfigs.EmailPoolKey, phoneNumber);
        if (res.IsNull)
            return null;

        return int.Parse(res!);
    }

    public async Task<DateTime?> GetDate (string phoneNumber) {
        var res = await _db.HashGetAsync(DBSettings.RedisConfigs.EmailDateKey, phoneNumber);
        if (res.IsNull)
            return null;

        return DateTime.Parse(res!);
    }

    public async Task<bool> RemoveCode (string phoneNumber) =>
        await _db.HashDeleteAsync(DBSettings.RedisConfigs.EmailPoolKey, phoneNumber);

    public async Task<bool> RemoveDate (string phoneNumber) =>
        await _db.HashDeleteAsync(DBSettings.RedisConfigs.EmailDateKey, phoneNumber);
}
