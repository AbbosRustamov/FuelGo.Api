using FuelGo.Api.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace FuelGo.Api.Infrastructure.Services;

public class StationCacheService : IStationCacheService
{
    private readonly IMemoryCache _cache;
    private static readonly HashSet<string> CacheKeys = new();

    public StationCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public T? Get<T>(string key)
    {
        _cache.TryGetValue(key, out T? value);
        return value;
    }

    public void Set<T>(string key, T value, TimeSpan duration)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = duration
        };

        _cache.Set(key, value, options);

        lock (CacheKeys)
        {
            CacheKeys.Add(key);
        }
    }

    public void Remove(string key)
    {
        _cache.Remove(key);

        lock (CacheKeys)
        {
            CacheKeys.Remove(key);
        }
    }

    public void RemoveByPrefix(string prefix)
    {
        List<string> keysToRemove;

        lock (CacheKeys)
        {
            keysToRemove = CacheKeys
                .Where(x => x.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        foreach (var key in keysToRemove)
        {
            _cache.Remove(key);
        }

        lock (CacheKeys)
        {
            foreach (var key in keysToRemove)
            {
                CacheKeys.Remove(key);
            }
        }
    }
}