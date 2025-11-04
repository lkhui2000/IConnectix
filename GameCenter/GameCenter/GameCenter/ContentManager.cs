using IConnectix.CommonLibrary.Helpers;
using IConnectix.CommonLibrary.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using IConnectix.GameCenter.Content;

namespace IConnectix.GameCenter
{
    public class ContentManager : IContentComposer
    {
        public ISiteCoordinator SiteCoordinator { get; set; }
        public IContentTemplateRepository ContentTemplateRepository { get; set; }


        public EmailContent ComposeEmailContent(string layoutPath, string contentName, object obj, string culture = null)
        {
            var cult = culture ?? this.SiteCoordinator.GetCurrenctCulture();
            var siteName = this.SiteCoordinator.GetSiteName();

            // 1. Get content from repository 
            var template = this.ContentTemplateRepository.GetTemplate(siteName, contentName, ContentTemplateType.Email);

            if (template == null)
                return null;

            // 2. compose content 
            var subject = new DummyCultureNamable() { Name = "", Names = template.Subjects }.GetCultureName(cult);
            var content = GetTemplate(template.Contents, cult);

            var message = new EmailContent()
            {
                Subject = TemplateTransformer.TransformTemplate(subject, obj),
                Details = TemplateTransformer.TransformTemplate(content, obj)
            };


            // 3. compose layout with content
            message.Details = TemplateTransformer.TransformTemplateFromVirtualFilePath(layoutPath, new { Content = message.Details });

            return message;
        }


        private static string separator = "$";
        private static string separatorEscape = "###";
        private static string UnescapeValue(string text)
        {
            return text.Replace(separatorEscape, separator);
        }
        private static string GetTemplate(string contents, string culture)
        {
            if (contents == null) return null;


            Regex r = new Regex(@"\s*" + culture + @"\s*=\s*([^" + separator + @"]*)\s*" + separator + @"*\s*", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline);
            MatchCollection ms = r.Matches(contents);
            
            return ms.Count > 0 ? UnescapeValue(ms[0].Groups[1].Value) : contents;
        }

        internal class DummyCultureNamable : ICultureNamable
        {
            public string Name { get; set; }

            public string Names { get; set; }
        }


        public string ComposeSMSContent(string contentName, object obj, string culture = null)
        {
            var cult = culture ?? this.SiteCoordinator.GetCurrenctCulture();
            var siteName = this.SiteCoordinator.GetSiteName();

            // 1. Get content from repository 
            var template = this.ContentTemplateRepository.GetTemplate(siteName, contentName, ContentTemplateType.SMS);

            if (template == null) return null;

            var localizeTemplate = GetTemplate(template.Contents, cult);

            return TemplateTransformer.TransformTemplate(localizeTemplate, obj);
        }


    }
}
