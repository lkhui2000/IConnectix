using IConnectix.GameCenter.Content;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.Repositories
{
    public class ContentTemplateRepository : IContentTemplateRepository
    {

        public Template GetTemplate(string siteName, string name, string type)
        {
            using (var c = new GameCenterDBContext())
            {
                return c.Templates.Where(x => x.Name == name && x.SiteName == siteName && x.TemplateTypeCode == type).FirstOrDefault();
            }
        }
    }
}
