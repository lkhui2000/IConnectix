using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace DynamicData.WebControls
{

    [Serializable]
    public class TreeViewCheckItem
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool? Checked { get; set; }
        public bool? Checkable { get; set; }

    }
}