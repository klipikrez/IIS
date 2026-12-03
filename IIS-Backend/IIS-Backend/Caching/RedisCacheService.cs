using System.Text.Json;
using StackExchange.Redis;

namespace IIS_API.Caching
{
    public class RedisCacheService : ICacheService
    {
        private IDatabase Database { get; }

        public RedisCacheService(IConnectionMultiplexer connectionMultiplexer)
        {
            Database = connectionMultiplexer.GetDatabase();
        }

        public async Task<T?> GetRecord<T>(string key)
        {
            var record = await Database.StringGetAsync(key);

            if (record.IsNull)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(record.ToString());
        }

        public Task<bool> SetRecord<T>(string key, T data)
        {
            return Database.StringSetAsync(key, JsonSerializer.Serialize(data));
        }

        public Task<bool> DeleteRecord(string key)
        {
            return Database.KeyDeleteAsync(key);
        }
    }
}
