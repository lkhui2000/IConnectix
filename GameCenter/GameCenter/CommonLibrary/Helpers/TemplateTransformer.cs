using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace IConnectix.CommonLibrary.Helpers
{
    public class TemplateTransformer
    {
        public TemplateTransformer()
        {
        }

        public static string TransformTemplate(string template, object o)
        {
            return new TemplateTransformer().GetResult(template, o);
        }

        public static string TransformTemplateFromVirtualFilePath(string templateFile, object o)
        {
            return new TemplateTransformer().GetResultFromVirtualFilePath(templateFile, o);
        }

        public static string TransformTemplateFromFilePath(string template, object o)
        {
            return new TemplateTransformer().GetResultFromFilePath(template, o);
        }

        public string GetResult(string template, object o)
        {
            var result = template;
            var ps = o.GetType().GetProperties();
            ps.ToList().ForEach(x =>
            {
                try
                {
                    if (!x.CanRead) return;
                    var re = new Regex("{" + x.Name + @"(:[^}]*)?}");
                    result = re.Replace(result, y =>
                    {
                        var fre = new Regex("({" + x.Name + ")((:[^}]*)?)(})");
                        var f = fre.Replace(y.Value, "$2");
                        return String.Format("{0" + f + "}", x.GetValue(o, new object[] { }));
                    });
                    //var re = new Regex(@"\{" + x.Name + @"\}");
                    //result = re.Replace(result, x.GetValue(o, new object[] { }).ToString());

                }
                catch
                {
                }
            });
            return result;
        }

        public string GetResultFromVirtualFilePath(string templateFile, object o)
        {
            var template = ReadContentFromVirtualFilePath(templateFile);
            return this.GetResult(template, o);
            //var filePath = HttpContext.Current.Server.MapPath(templateFile);
            //return this.GetResultFromFilePath(filePath, o);
        }

        public string GetResultFromFilePath(string templateFile, object o)
        {
            var template = ReadContentFromFilePath(templateFile);
            return this.GetResult(template, o);
        }

        public static string ReadContentFromVirtualFilePath(string virtualFilePath)
        {
            var actualfilePath = HttpContext.Current.Server.MapPath(virtualFilePath);
            return ReadContentFromFilePath(actualfilePath);
        }

        public static string ReadContentFromFilePath(string fileName)
        {
            if (!File.Exists(fileName))
                throw new System.IO.FileNotFoundException("File Not Exist!", fileName);

            try
            {
                FileStream fs = File.Open(fileName, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                var result = sr.ReadToEnd();
                fs.Close();
                sr.Close();
                return result;
            }
            catch (Exception ex)
            {
                throw new System.IO.FileLoadException("Error loading template.", fileName, ex);
            }
        }
    }
}