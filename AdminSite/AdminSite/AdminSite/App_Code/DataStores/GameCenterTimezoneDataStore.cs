using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using IConnectix.CommonData.Timezone;
using System.ComponentModel.Composition;
using IConnectix.CommonLibrary.Helpers;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Composition;
using DataModels;
using DataModels.GameCenterModel;



[Export(typeof(ITimezoneOptionStore))]
[ExportMetadata(MetadataProperty.Name, "GameCenterTimezoneDataStore")]
[ExportMetadata(MetadataProperty.Version, "2.0")]

public class GameCenterTimezoneDataStore : ITimezoneOptionStore
{
    private static List<Timezone> timezonelist;
	public GameCenterTimezoneDataStore()
	{
        if (timezonelist != null) return;

        using (var context = new BackOfficeGameCenterDataContext())
        {
            timezonelist = context.Timezones.ToList();
            //this.timezonelist = context.Timezones.ToList();
            //context.Timezones.ToList().ConvertAll(x => new TimezoneOption() { Offset = x.Offset, CultureName = x.GetCultureName(), ShortName = x.Name });
        }
	}

    public TimezoneOption GetTimezoneOption(int offset)
    {
        var f = new Func<TimezoneOption>(() =>
        {
            return timezonelist.Where(x => x.Offset == offset).ToList().ConvertAll(x => new TimezoneOption() { Offset = x.Offset, CultureName = x.GetCultureName(), ShortName = x.Name }).FirstOrDefault();
        });
        return f.GetCache(offset.ToString(), TimeSpan.FromDays(1));
        //return timezonelist.Where(x => x.Offset == offset).ToList().ConvertAll(x => new TimezoneOption() { Offset = x.Offset, CultureName = x.GetCultureName(), ShortName = x.Name }).FirstOrDefault();
    }

    public IEnumerable<TimezoneOption> GetTimezoneOptions()
    {
        var f = new Func<List<TimezoneOption>>(() =>
        {
            return timezonelist.ConvertAll(x => new TimezoneOption() { Offset = x.Offset, CultureName = x.GetCultureName(), ShortName = x.Name });
        });
        return f.GetCache(TimeSpan.FromDays(1));
        //return timezonelist.ConvertAll(x => new TimezoneOption() { Offset = x.Offset, CultureName = x.GetCultureName(), ShortName = x.Name });
    }
}