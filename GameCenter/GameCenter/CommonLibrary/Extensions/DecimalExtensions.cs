using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class DecimalExtensions
    {
        public static decimal RoundUp(this decimal input, int places)
        {
            double multiplier = Math.Pow(10, Convert.ToDouble(places));
            return Math.Ceiling(input * Convert.ToDecimal(multiplier)) / Convert.ToDecimal(multiplier);
        }        
    }
}
