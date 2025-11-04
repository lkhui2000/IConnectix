using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public class MemberManager : IMemberManager
    {
        public IMemberRepository MemberRepository { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        #region IMemberManager

        public Member GetMember(string memberCode = null, int? memberID = null, string memberEmail = null)
        {
            string siteName = memberID==null?this.SiteCoordinator.GetSiteName():null;
            return this.MemberRepository.GetMember(siteName, memberCode, memberID,memberEmail);
        }

        public Result CreateMember(Member member)
        {
            member.SiteName = this.SiteCoordinator.GetSiteName();
            member.Active = true;
            return this.MemberRepository.CreateMember(member);
        }

        public Result UpdateMember(Member member)
        {
            if (string.IsNullOrEmpty(member.SiteName))
                member.SiteName = this.SiteCoordinator.GetSiteName();
            //member.SiteName = this.SiteCoordinator.GetSiteName();
            return this.MemberRepository.UpdateMember(member);
        }

        public ICollection<ValidationResult> ValidatateMember(Member member)
        {
            return this.MemberRepository.ValidateMember(member);
        }

        public bool MemberCodeExist(string memberCode)
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.MemberRepository.MemberCodeExist(siteName, memberCode);
        }

        public bool EmailExists(string email)
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.MemberRepository.EmailExists(siteName, email);
        }

        public bool contactNoExists(string contactNo)
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.MemberRepository.ContactNoExists(siteName, contactNo);
        }
        #endregion


        public IEnumerable<MemberBankAccount> GetMemberBankAccounts(string memberCode = null, int? memberID = null, int? memberBankAccountID = null)
        {
            return this.MemberRepository.GetMemberBankAccounts(memberCode, memberID, memberBankAccountID);
        }

        public Result CreateMemberBankAccount(MemberBankAccount memberBankAccount)
        {
            return this.MemberRepository.CreateMemberBankAccount(memberBankAccount);
        }

        public Result UpdateMemberBankAccount(MemberBankAccount memberBankAccount)
        {
            return this.MemberRepository.UpdateMemberBankAccount(memberBankAccount);
        }
    }
}
