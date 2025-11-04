using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.Content
{

    public class EmailContent
    {
        public string Subject { get; set; }

        public string Details { get; set; }
    }

    public static class ContentTemplateType
    {
        public const string Email = "Email";
        public const string SMS = "SMS";
    }


    public interface IContentTemplateRepository
    {
        Template GetTemplate(string siteName, string name, string type);
    }

    public interface IContentComposer
    {
        EmailContent ComposeEmailContent(string layoutPath, string contentName, object obj, string culture = null);
        string ComposeSMSContent(string contentName, object obj, string culture = null);
    }
}
