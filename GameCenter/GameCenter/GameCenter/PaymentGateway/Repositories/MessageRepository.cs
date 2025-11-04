using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace IConnectix.GameCenter.Repositories
{
    public class MessageRepository : IMessageRepository
    {

        public IEnumerable<SiteMessage> GetSiteMessages(string siteName, int timezoneOffset, int? memberID, string culture, bool? isPublic = null, int pageSize = 10, int pageIndex = 1)
        {
            using (var c = new GameCenterDBContext())
            {
                return GetQueryableSiteMessages(c, siteName, timezoneOffset, memberID, culture, isPublic).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            }
        }

        public int GetSiteMessagesPageCount(string siteName, int timezoneOffset, int? memberID, string culture, bool? isPublic = null, int pageSize = 10)
        {
            using (var c = new GameCenterDBContext())
            {
                var count = GetQueryableSiteMessages(c, siteName, timezoneOffset, memberID, culture, isPublic).Count();
                return (count + pageSize - (count % pageSize)) / pageSize;
            }
        }

        private IQueryable<SiteMessage> GetQueryableSiteMessages(GameCenterDBContext context, string siteName, int timezoneOffset, int? memberID, string culture, bool? isPublic = null)
        {
            var today = DateTime.UtcNow.AddMinutes(timezoneOffset);
            var messages = from m in context.Messages.OfType<SiteMessage>()
                           //from t in m.Tags
                           where m.SiteName == siteName
                           && m.IsDraft == false
                           && (m.PublishDate == null || m.PublishDate <= today)
                           && (m.ExpiryDate == null || m.ExpiryDate > today)
                           && (m.LanguageCode == null || m.LanguageCode == culture)
                           && (!m.Tags.Any() || m.Tags.Any(x=>x.Members.Any(z=>z.ID == memberID)))
                           //&& (!m.Tags.Any() || (memberID != null && t.Members.Any(z => z.ID == memberID)))
                           && (isPublic == null || m.IsPublic == isPublic)
                           orderby (m.PublishDate == null ? m.UpdatedDate : m.PublishDate) descending
                           select m;
            return messages;
        }


        private IQueryable<MemberMessage> GetQueryableMemberMessages(GameCenterDBContext context, string siteName, int memberID)
        {
            
            var messages = from m in context.Messages.OfType<MemberMessage>()
                           where m.SiteName == siteName
                           && m.MemberID == memberID
                           //&& (m.LanguageCode == null || m.LanguageCode == culture)
                           orderby m.UpdatedDate descending
                           select m;

            return messages;
        }



        public int GetFlattenMemberMessagesPageCount(string siteName, int memberID, int pageSize = 10)
        {
            using (var c = new GameCenterDBContext())
            {
                var count = this.GetQueryableMemberMessages(c, siteName, memberID).Count();
                return (count + pageSize - (count % pageSize)) / pageSize;
            }
        }

        public IEnumerable<MemberMessage> GetFlattenMemberMessages(string siteName, int memberID, int pageSize = 10, int pageIndex = 1)
        {
            using (var c = new GameCenterDBContext())
            {
                return this.GetQueryableMemberMessages(c, siteName, memberID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            }
        }





        public void InsertMemberMessage(MemberMessage message)
        {
            using (var c = new GameCenterDBContext())
            {
                c.Messages.Add(message);
                c.SaveChanges();
            }
        }

        public SiteMessage GetSiteMessage(long messageID)
        {
            using (var c = new GameCenterDBContext())
            {
                return c.Messages.OfType<SiteMessage>().Where(x => x.ID == messageID).FirstOrDefault();
            }
        }
    }
}
