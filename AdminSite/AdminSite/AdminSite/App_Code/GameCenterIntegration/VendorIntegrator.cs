using DataModels.GameCenterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GameCenter
{
    public interface IVendorIntegratorRepository
    {
        bool VendorAccountExist(string vendorCode, string accountName);

        bool VendorAccountNameApplied(string vendorCode, string accountName);

        void UpdateVendorAccount(string vendorCode, string accountName, bool active, int timezoneOffset, int fiscalTimeOffset, bool supportWebSite, bool supportMobile, string remark);

        void InsertNewVendorAccount(string vendorCode, string accountName, bool active, int timezoneOffset, int fiscalTimeOffset, bool supportWebSite, bool supportMobile, string remark);

    }

    public class DefaultVendorIntegratorRepository : IVendorIntegratorRepository
    {
        public bool VendorAccountExist(string vendorCode, string accountName)
        {
            using (var c = new BackOfficeGameCenterDataContext()) 
            {
                return c.VendorAccounts.Where(x => x.VendorCode == vendorCode && x.Name == accountName).Count() > 0;
            }
        }

        public bool VendorAccountNameApplied(string vendorCode, string accountName)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                return c.VendorAccounts.Where(x => x.Name == accountName && x.VendorCode != vendorCode).Count() > 0;
            }
        }

        public void UpdateVendorAccount(string vendorCode, string accountName, bool active, int timezoneOffset, int fiscalTimeOffset, bool supportWebSite, bool supportMobile, string remarks)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                var account = c.VendorAccounts.Where(x => x.VendorCode == vendorCode && x.Name == accountName).FirstOrDefault();
                account.Active = active;
                account.TimezoneOffset = timezoneOffset;
                account.FiscalTimeOffset = fiscalTimeOffset;
                account.SupportWebSite = supportWebSite;
                account.SupportMobile = supportMobile;
                account.Remarks = remarks;
                c.SaveChanges();
            }
        }


        public void InsertNewVendorAccount(string vendorCode, string accountName, bool active, int timezoneOffset, int fiscalTimeOffset, bool supportWebSite, bool supportMobile, string remarks)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                var account = new VendorAccount()
                {
                    VendorCode = vendorCode,
                    Name = accountName,
                    Active = active,
                    TimezoneOffset = timezoneOffset,
                    FiscalTimeOffset = fiscalTimeOffset,
                    IsGameAccount = true,
                    IsMemberTransferable = true,
                    IsMemberViewable = true,
                    SupportWebSite = supportWebSite,
                    SupportMobile = supportMobile,
                    Remarks = remarks
                };
                c.VendorAccounts.Add(account);
                c.SaveChanges();
            }
        }
    }
    public class GameVendorIntegrator
    {
        public IVendorIntegratorRepository Repository { get; set; }

        public GameVendorIntegrator()
            : this(new DefaultVendorIntegratorRepository())
        {
        }
        public GameVendorIntegrator(IVendorIntegratorRepository repository)
        {
            this.Repository = repository;
        }

        public bool VendorAccountNameAppliedByOtherVendor(string vendorCode, string accountName)
        { 
            return this.Repository.VendorAccountNameApplied(vendorCode, accountName);
        }

        public void UpdateVendorAccount(string vendorCode, string accountName, bool active, int timezoneOffset, int fiscalTimeOffset, bool supportWebSite, bool supportMobile, string remarks)
        {
            var applied = this.VendorAccountNameAppliedByOtherVendor(vendorCode, accountName);
            

            if (applied)
                throw new InvalidOperationException(Resources.VendorIntegratorResource.VendorAccountNameApplied);

            var exist = this.Repository.VendorAccountExist(vendorCode, accountName);

            if (exist)
            {
                this.Repository.UpdateVendorAccount(vendorCode, accountName, active, timezoneOffset, fiscalTimeOffset, supportWebSite, supportMobile, remarks);
            }
            else 
            {
                this.Repository.InsertNewVendorAccount(vendorCode, accountName, active, timezoneOffset, fiscalTimeOffset, supportWebSite, supportMobile, remarks);
            }

        }

    }
}
