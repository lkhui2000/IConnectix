using IConnectix.CommonLibrary.Helpers;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;


namespace IConnectix.GameCenter
{

    public interface IMessageRepository
    {
        SiteMessage GetSiteMessage(long messageID);

        int GetSiteMessagesPageCount(string siteName, int timezoneOffset, int? memberID, string culture, bool? isPublic = null, int pageSize = 10);
        IEnumerable<SiteMessage> GetSiteMessages(string siteName, int timezoneOffset, int? memberID, string culture, bool? isPublic = null, int pageSize = 10, int pageIndex = 1);

        int GetFlattenMemberMessagesPageCount(string siteName, int memberID, int pageSize = 10);
        IEnumerable<MemberMessage> GetFlattenMemberMessages(string siteName, int memberID, int pageSize = 10, int pageIndex = 1);

        void InsertMemberMessage(MemberMessage message);
    }


    public interface IMessageManager
    {
        SiteMessage GetSiteMessage(long messageID);

        IEnumerable<SiteMessage> GetSiteMessages(Member member, string culture, out int totalPage, int pageSize = 10, int pageIndex = 1);

        IEnumerable<MemberMessage> GetFlattenMemberMessages(Member member, out int totalPage, int pageSize = 10, int pageIndex = 1);

        Result<MemberMessage> CreateMemberMessage(Member member, string title, string details, long? parentMessageID = null);
    }


    public class MessageManager : IMessageManager
    {
        public IMessageRepository MessageRepository { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public MessageManager(IMessageRepository messageRepository ) 
        {
            this.MessageRepository = messageRepository;
        }

        public IEnumerable<SiteMessage> GetSiteMessages(Member member, string culture,  out int totalPage, int pageSize = 10, int pageIndex = 1)
        {
            var site = this.SiteCoordinator.Site;
            var isPublic = (member == null) ? true : (bool?)null;
            Func<int> f = new Func<int>(()=>{
                return this.MessageRepository.GetSiteMessagesPageCount(site.Name, site.TimezoneOffset.Value, (member == null) ? (int?)null : member.ID, culture, isPublic, pageSize);
            });
            var count = f.GetCache(string.Format("{0}{1}{2}{3}{4}{5}", site.Name, site.TimezoneOffset ?? 480, (member == null) ? (int?)null : member.ID, culture, isPublic, pageSize), TimeSpan.FromHours(1));
            totalPage = count;
            return this.MessageRepository.GetSiteMessages(site.Name, site.TimezoneOffset ?? 480, (member == null) ? (int?)null : member.ID, culture, isPublic, pageSize, pageIndex);
        }

        public IEnumerable<MemberMessage> GetFlattenMemberMessages(Member member, out int totalPage, int pageSize = 10, int pageIndex = 1)
        {
            totalPage = 0;
            if (member == null) return null;

            var site = this.SiteCoordinator.Site;
            Func<int> f = new Func<int>(() =>
            {
                return this.MessageRepository.GetFlattenMemberMessagesPageCount(site.Name, member.ID, pageSize);
            });
            var count = f.GetCache(string.Format("{0}{1}{2}", site.Name, member.ID, pageSize), TimeSpan.FromMinutes(30));
            totalPage = count;
            return this.MessageRepository.GetFlattenMemberMessages(site.Name, member.ID, pageSize, pageIndex);
        }

        public Result<MemberMessage> CreateMemberMessage(Member member, string title, string details, long? parentMessageID = null)
        {
            var a = new Func<MemberMessage>(() =>
            {
                var site = this.SiteCoordinator.Site;
                var message = new MemberMessage()
                {
                    MemberID = member.ID,
                    Title = title,
                    Details = details,
                    LanguageCode = null,
                    SiteName = site.Name,
                    ParentMessageID = parentMessageID,
                    FromMember = true
                };
                this.MessageRepository.InsertMemberMessage(message);
                return message;
            });
            var r = a.CallWithTryCatchEnvelope();
            if (!r.Success && r.Exception != null) {
                r.Exception.LogIt("Failed to create MemberMessage");
            }
            return r.Success ? Result<MemberMessage>.ReturnSuccess(r.Return) : new Result<MemberMessage>(false);
        }

        public SiteMessage GetSiteMessage(long messageID)
        {
            return this.MessageRepository.GetSiteMessage(messageID);
        }
    }


}
