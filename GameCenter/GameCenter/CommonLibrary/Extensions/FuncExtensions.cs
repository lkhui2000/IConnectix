using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;


namespace IConnectix.CommonLibrary.Extensions
{
    public static class FuncExtensions
    {
        public class TryCatchResult : TryCatchResult<object>
        { 
        }

        public class TryCatchResult<T>
        {
            public int Tries { get; set; } 

            public bool Success { get; set; }

            public T Return { get; set; }

            public Exception Exception { get; set; }
        }

        public static TryCatchResult CallWithTryCatchEnvelope(this Action act, int @try = 1, int sleep = 0)
        {
            var list = new List<Exception>();
            var count = 0;
            var success = false;

            do
            {
                try
                {
                    if (count != 0) Thread.Sleep(sleep);
                    act.Invoke();
                    success = true;
                }
                catch (Exception e)
                {
                    list.Add(e);
                }
            } while (++count < @try && !success);

            return new TryCatchResult()
            {
                Return = null,
                Success = success,
                Tries = count,
                Exception = (success && list.Count() == 0) ? null : (list.Count() == 1 ? list.First() : new AggregateException(list))
            };
        }

        public static TryCatchResult<T> CallWithTryCatchEnvelope<T>(this Func<T> func, int @try = 1, int sleep = 0)
        {
            var list = new List<Exception>();
            T result = default(T);
            var success = false;
            var count = 0;
            do
            {
                try
                {
                    result = func.Invoke();
                    success = true;
                }
                catch (Exception e)
                {
                    list.Add(e);
                }
            } while (++count < @try && !success);

            return new TryCatchResult<T>()
            {
                Return = result,
                Success = success,
                Tries = count,
                Exception = (success && list.Count() == 0) ? null : (list.Count() == 1 ? list.First() : new AggregateException(list))
            };
        }
        /*
        public static TryCatchResult<object> CallWithTryCatchEnvelope(this Action act)
        {
            var list = new List<Exception>();
            var success = false;
            try
            {
                act.Invoke();
                success = true;
            }
            catch (Exception e)
            {
                list.Add(e);
            }
            return new TryCatchResult<object>() { Result = null, Success = success, Tries = 1, Exception = new AggregateException(list) };
        }

        public static TryCatchResult<T> CallWithTryCatchEnvelope<T>(this Func<T> func) 
        {
            var list = new List<Exception>();
            T result = default(T);
            var success = false;
            try
            {
                result = func.Invoke();
                success = true;
            }
            catch (Exception e)
            {
                list.Add(e);
            }
            return new TryCatchResult<T>() { Result = result, Success = success, Tries = 1, Exception = new AggregateException(list) };
        }
        */
    }
}