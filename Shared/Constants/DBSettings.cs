namespace Shared.Constants;
public static class DBSettings {
#pragma warning disable CS8601 // Possible null reference assignment.
    public static readonly string ApplicationDbContextConnectionString = Environment.GetEnvironmentVariable("DBConnection");
#pragma warning restore CS8601 // Possible null reference assignment.
    //public const string ApplicationDbContextConnectionString = "Server=localhost;Port=3309;Database=main;Uid=root;Pwd=89309df4-7a2d-45a9-4768-d697572db520";
    public static class RedisConfigs {
        public const string ConnectionString = "scratchcatch.redis";
        public const string EmailPoolKey = "EmailPool";
        public const string EmailDateKey = "EmailDate";
    }
}
