using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

/// <summary>
/// Summary description for Class1
/// </summary>
namespace DynamicData
{
    public class CustomEntityTemplateUserControl : EntityTemplateUserControl
    {
        protected override void OnInit(EventArgs e)
        {
            //DependencyComposer.Compose(this);
            base.OnInit(e);
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }
    }
}