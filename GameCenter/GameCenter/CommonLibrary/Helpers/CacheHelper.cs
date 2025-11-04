using System;
using System.Web;

namespace IConnectix.CommonLibrary.Helpers
{
    public static class CacheHelper
    {

        /// <summary>
        /// Insert value into the cache using
        /// appropriate name/value pairs
        /// Default expired in next day
        /// </summary>
        /// <typeparam name="T">Type of cached item</typeparam>
        /// <param name="o">Item to be cached</param>
        /// <param name="key">Name of item</param>
        public static void Add<T>(string key, T o) where T : class
        {
            // NOTE: Apply expiration parameters as you see fit.
            // In this example, I want an absolute 
            // timeout so changes will always be reflected 
            // at that time. Hence, the NoSlidingExpiration.  
            HttpContext.Current.Cache.Insert(key, o, null, DateTime.Now.Date.AddDays(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }

        /// <summary>
        /// Insert value into the cache using
        /// appropriate name/value pairs
        /// </summary>
        /// <typeparam name="T">Type of cached item</typeparam>
        /// <param name="o">Item to be cached</param>
        /// <param name="key">Name of item</param>
        /// <param name="timeOut">Time out in minutes</param>
        public static void Add<T>(string key, T o, int timeOut) where T : class
        {
            // NOTE: Apply expiration parameters as you see fit.
            // In this example, I want an absolute 
            // timeout so changes will always be reflected 
            // at that time. Hence, the NoSlidingExpiration.  
            HttpContext.Current.Cache.Insert(key, o, null, DateTime.Now.AddMinutes(timeOut), System.Web.Caching.Cache.NoSlidingExpiration);
        }

        public static void Save<T>(string key, T o) where T : class
        {
            if (Exists(key))
            {
                HttpContext.Current.Cache.Remove(key);
            }

            HttpContext.Current.Cache.Insert(key, o, null, DateTime.Now.Date.AddDays(1), System.Web.Caching.Cache.NoSlidingExpiration);
        }

        /// <summary>
        /// Remove item from cache 
        /// </summary>
        /// <param name="key">Name of cached item</param>
        public static void Remove(string key)
        {
            HttpContext.Current.Cache.Remove(key);
        }

        /// <summary>
        /// Check for item in cache
        /// </summary>
        /// <param name="key">Name of cached item</param>
        /// <returns></returns>
        public static bool Exists(string key)
        {
            return HttpContext.Current.Cache[key] != null;
        }

        /// <summary>
        /// Retrieve cached item
        /// </summary>
        /// <typeparam name="T">Type of cached item</typeparam>
        /// <param name="key">Name of cached item</param>
        /// <returns>Cached item as type</returns>
        public static T Get<T>(string key) where T : class
        {
            try
            {
                return (T)HttpContext.Current.Cache[key];
            }
            catch
            {
                return null;
            }
        }

        public static bool TryGet<T>(string key, out T value)
        {
            try
            {
                if (Exists(key))
                {
                    value = (T) HttpContext.Current.Cache[key];
                    return true;
                }

                value = default(T);
                return false;
            }
            catch (InvalidCastException)
            {
                value = default(T);
                return false;
            }
            catch (Exception ex)
            {
                value = default(T);
                return false;
            }
        }
    }
}
