using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Core.Infra
{
    public class MemoryCacheManager : ICacheManager
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheManager(IMemoryCache cache)
        {
            _cache = cache;
        }

        public T Get<T>(string key)
        {
            return _cache.TryGetValue(key, out var value) ? (T)value : default;
        }

        public void Set(string key, object data, int cacheTime)
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(cacheTime)
            };
            _cache.Set(key, data, options);
        }

        public bool IsSet(string key)
        {
            return _cache.TryGetValue(key, out _);
        }

        public void Remove(string key)
        {
            _cache.Remove(key);
        }

        public void RemoveByPattern(string pattern)
        {
            // Not implemented: IMemoryCache does not support pattern removal natively
        }

        public void Clear()
        {
            // Not implemented: IMemoryCache does not support clearing all entries natively
        }
    }
}
