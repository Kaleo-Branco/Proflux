using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Infra;

public static class CacheExtensions
{
    public static T Get<T>(this ICacheManager cacheManager, string key, Func<T> acquire)
    {
        return cacheManager.Get(key, 60, acquire);
    }

    public static T Get<T>(this ICacheManager cacheManager, string key, int cacheTime, Func<T> acquire)
    {
        if (cacheManager.IsSet(key))
        {
            return cacheManager.Get<T>(key);
        }

        T val = acquire();
        if (cacheTime > 0)
        {
            cacheManager.Set(key, val, cacheTime);
        }

        return val;
    }
}
