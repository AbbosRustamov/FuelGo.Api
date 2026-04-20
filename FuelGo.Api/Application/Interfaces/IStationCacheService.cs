namespace FuelGo.Api.Application.Interfaces;

public interface IStationCacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan duration);
    void Remove(string key);
    void RemoveByPrefix(string prefix);
}