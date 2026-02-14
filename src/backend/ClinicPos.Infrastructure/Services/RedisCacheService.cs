using System.Text.Json;
using ClinicPos.Core.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Net;

namespace ClinicPos.Infrastructure.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly IConnectionMultiplexer _redis;
    private readonly ITenantService _tenantService;

    public RedisCacheService(IDistributedCache cache, IConnectionMultiplexer redis, ITenantService tenantService)
    {
        _cache = cache;
        _redis = redis;
        _tenantService = tenantService;
    }

    private string GetScopedKey(string key)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (string.IsNullOrEmpty(tenantId)) throw new InvalidOperationException("Tenant ID is required for caching.");
        return $"tenant:{tenantId}:{key}";
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var scopedKey = GetScopedKey(key);
        var data = await _cache.GetStringAsync(scopedKey);
        
        if (string.IsNullOrEmpty(data)) return default;

        try 
        {
            return JsonSerializer.Deserialize<T>(data);
        }
        catch
        {
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        var scopedKey = GetScopedKey(key);
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(5)
        };

        var data = JsonSerializer.Serialize(value);
        await _cache.SetStringAsync(scopedKey, data, options);
    }

    public async Task RemoveAsync(string key)
    {
        var scopedKey = GetScopedKey(key);
        await _cache.RemoveAsync(scopedKey);
    }

    public async Task RemoveByPrefixAsync(string prefixKey)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (string.IsNullOrEmpty(tenantId)) return;
        
        var pattern = $"tenant:{tenantId}:{prefixKey}*";
        var server = _redis.GetServer(_redis.GetEndPoints().FirstOrDefault());
        
        if (server == null) return;

        foreach (var key in server.Keys(pattern: pattern))
        {
            await _redis.GetDatabase().KeyDeleteAsync(key);
        }
    }
}
