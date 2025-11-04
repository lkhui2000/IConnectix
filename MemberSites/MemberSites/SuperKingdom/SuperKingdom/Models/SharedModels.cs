using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SuperKingdom.Models
{
    public class PagingViewModel<T>
    {
        public int Size { get; set; }
        public int Start { get; set; }
        public int Total { get; set; }
        public List<T> Records { get; set; }
    }

}