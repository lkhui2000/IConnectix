using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class FuncCacheExtensions
    {
        #region GetCache

        private static readonly TimeSpan defaultSlidingExpiration = TimeSpan.FromMinutes(30);

        public static bool CacheExist<R>(this Func<R> f, string key)
        {
            var cache = MemoryCache.Default;
            return cache[key] != null;
        }

        public static bool CacheExist<R>(this Func<R> f)
        {
            var key = GenerateUniqueKeyForNonKeyMethod<R>(f);
            return f.CacheExist(key);
        }

        public static void ClearCache<R>(this Func<R> f)
        {
            var key = GenerateUniqueKeyForNonKeyMethod<R>(f);
            f.ClearCache(key);
        }

        public static void ClearCache<R>(this Func<R> f, string key)
        {
            var cache = MemoryCache.Default;
            if (cache[key] != null)
                cache.Remove(key);
        }

        public static R GetCache<R>(this Func<R> f, string key, TimeSpan? slidingExpiration = null)
        {
            var result = default(R);
            var cache = MemoryCache.Default;
            if (cache[key] == null)
            {

                CacheItemPolicy p = new CacheItemPolicy()
                {
                    SlidingExpiration = slidingExpiration ?? defaultSlidingExpiration, //ObjectCache.NoSlidingExpiration,
                    //AbsoluteExpiration = ObjectCache.InfiniteAbsoluteExpiration,
                    //SlidingExpiration = slidingExpiration ?? new TimeSpan(0, 30, 0),
                    //AbsoluteExpiration = absoluteExpiration ?? ObjectCache.InfiniteAbsoluteExpiration,
                    Priority = CacheItemPriority.Default,
                };
                result = f();
                if (result != null)
                    cache.Set(key, result, p);
            }
            else
            {
                result = (R)cache[key];
            }
            return result;
        }

        public static R GetCache<R>(this Func<R> f, TimeSpan? slidingExpiration = null)
        {
            var key = GenerateUniqueKeyForNonKeyMethod<R>(f);
            return f.GetCache(key, slidingExpiration);
        }

        private static string GenerateUniqueKeyForNonKeyMethod<R>(Func<R> f)
        {
            var key = f.Method.Name + "___";
            return key;
        }

        #endregion

    }
}
