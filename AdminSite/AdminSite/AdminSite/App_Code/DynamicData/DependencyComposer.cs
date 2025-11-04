using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.Composition;
using System.Web.DynamicData;

namespace DynamicData
{
    public static class DependencyComposer
    {
        
        public static void Compose(CustomEntityTemplateUserControl o)
        {
            var container = Global.MEFCompositionContainer;
            lock (container)
            {
                container.ComposeParts(o);
            }
        }

        public static void Compose(FieldTemplateUserControl o)
        {
            var container = Global.MEFCompositionContainer;
            lock (container)
            {
                container.ComposeParts(o);
            }
        }

        public static void Compose(QueryableFilterUserControl o)
        {
            var container = Global.MEFCompositionContainer;
            lock (container)
            {
                container.ComposeParts(o);
            }
        }


    } 
}
