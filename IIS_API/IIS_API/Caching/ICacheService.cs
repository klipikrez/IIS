namespace IIS_API.Caching
{
    public interface ICacheService
    {
        public Task<T?> GetRecord<T>(string key);
        public Task<bool> SetRecord<T>(string key, T data);
        public Task<bool> DeleteRecord(string key);
    }
}
