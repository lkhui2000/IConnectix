using DataModels;
using DataModels.GameCenterModel;
using IConnectix.CommonData.Language;
using IConnectix.CommonLibrary.Composition;
using IConnectix.CommonLibrary.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;


[Export(typeof(ILanguageOptionStore))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata(MetadataProperty.Name, "GameCenterLanguageOptionStore")]
[ExportMetadata(MetadataProperty.Version, "10.0")]
public class GameCenterLanguageOptionStore : ILanguageOptionStore
{
    private List<Language> Languages;
    public GameCenterLanguageOptionStore()
    {
        using (var context = new BackOfficeGameCenterDataContext())
        {
            this.Languages = context.Languages.ToList();
        }
    }
    public IEnumerable<LanguageOption> GetLanguageOptions()
    {
        return this.Languages.ToList().ConvertAll(x => new LanguageOption() { Code = x.Code, CultureName = x.GetCultureName(), Name = x.Name });
    }

    public LanguageOption GetLanguageOption(string code)
    {
        return this.GetLanguageOptions().Where(x => x.Code == code).FirstOrDefault();
    }
}


