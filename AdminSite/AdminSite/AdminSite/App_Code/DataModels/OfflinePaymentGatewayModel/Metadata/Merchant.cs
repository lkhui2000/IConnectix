namespace DataModels.OfflinePaymentGatewayModel
{
    using DataModels.OfflinePaymentGatewayModel.Metadata;
    using DataModels.PaymentOfflineModel;
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Data;
    using System.Data.Entity;
    using System.Linq;
    using IConnectix.CommonLibrary.Extensions;




    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGMerchantResource), Name = "Merchant")]
    [MetadataType(typeof(MetaMerchant))]
    [AllowDelete(false)]
    public partial class Merchant : IAuditable, IEntityInsertable, IEntityUpdatable, IEntityDeletable
    {
        public override string ToString()
        {
            return this.Name;
        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {

        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() =>
            {
                DeletedAction_PaymentOfflineDB(this);
                DeletedAction_PaymentAccountIntegrator(this);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Offline Merchant Deleted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToDeActivePaymentAccount);
            }

        }

        public void Updating(object sender, EntityChangingEventArg args)
        {

        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var act = new Action(() =>
            {
                this.UpdatedAction_PaymentOfflineDB(this);
                this.UpdatedAction_PaymentAccountIntegrator(this);
            });
            var result = act.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception!=null) {
                result.Exception.LogIt("Exception occur during Offline Merchant Updated.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToUpdatePaymentAccount);
            }
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            try
            {
                InsertingAction_PaymentAccountIntegrator(this);
            }
            catch (Exception e) {
                args.ChangingEventArgs.Cancel = true;
                args.Page.MessageFail(e.Message);
            }
            
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() => {
                this.InsertedAction_PaymentOfflineDB(this);
                this.InsertedAction_PaymentAccountIntegrator(this);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null) {
                result.Exception.LogIt("Exception occur during Offline Merchant Inserted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToInsertPaymentAccount);
            }
        }

        #region PaymentAccountIntegrator

        private void InsertingAction_PaymentAccountIntegrator(Merchant merchant)
        {
            var i = new PaymentAccountIntegrator();
            if (i.PaymentAccountNameAppliedByOtherVendor("Offline", merchant.Name))
                throw new InvalidOperationException(Resources.PaymentAccountIntegratorResource.PaymentAccountNameApplied);
        }
        private void InsertedAction_PaymentAccountIntegrator(Merchant merchant)
        {
            var i = new PaymentAccountIntegrator();
            var cbs = merchant.BankAccounts.ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
            i.UpdatePaymentAccount("Offline", merchant.Name, true, merchant.TimeZoneOffset ?? 480, true, false, cbs);
        }
        private void UpdatedAction_PaymentAccountIntegrator(Merchant merchant)
        {
            var i = new PaymentAccountIntegrator();
            var cbs = merchant.BankAccounts.ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
            i.UpdatePaymentAccount("Offline", merchant.Name, merchant.Active ?? false, merchant.TimeZoneOffset ?? 480, true, false, cbs);
        }
        private void DeletedAction_PaymentAccountIntegrator(Merchant merchant)
        {
            var i = new PaymentAccountIntegrator();
            var cbs = merchant.BankAccounts.ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
            i.UpdatePaymentAccount("Offline", merchant.Name, false, merchant.TimeZoneOffset ?? 480, true, false, cbs);
        }

        #endregion

        #region ActionToPaymentOfflineDB

        private void DeletedAction_PaymentOfflineDB(Merchant merchant)
        {
            using (var c = new PaymentOfflineDataContext())
            {
                var accounts = from a in c.OPPAccounts
                               where a.MerchantCode == merchant.Code
                               select a;
                accounts.ToList().ForEach(x => x.Active = false);
                c.SaveChanges();
            }
        }

        private void UpdatedAction_PaymentOfflineDB(Merchant merchant)
        {
            using (var c = new PaymentOfflineDataContext())
            {

                var accounts = (from a in c.OPPAccounts
                                where a.MerchantCode == merchant.Code && a.Name == merchant.Name
                                select a).ToList();

                if (accounts.Count == 0) goto AccountsNotExist;

                accounts.ForEach(x =>
                {
                    x.Active = merchant.Active ?? false;
                    x.SecurityCode = merchant.SecurityCode;
                    x.Remark = merchant.Remark;
                    x.SubmitURL = merchant.SubmitURL;
                });

                if (merchant.BankAccounts != null || merchant.BankAccounts.Count > 0)
                {
                    merchant.BankAccounts.ToList().ForEach(x =>
                    {
                        if (!c.OPPBanks.Any(y => y.Code == x.BankCode))
                            c.OPPBanks.Add(new OPPBank() { Code = x.BankCode, MapCode = x.BankCode, Name = x.BankCode });

                        if (!c.OPPCurrencies.Any(y => y.Code == x.CurrencyCode))
                            c.OPPCurrencies.Add(new OPPCurrency() { Code = x.CurrencyCode, MapCode = x.CurrencyCode, Name = x.CurrencyCode });

                    });
                }
                c.SaveChanges();
                return;
            }

        AccountsNotExist:
            InsertedAction_PaymentOfflineDB(merchant);

        }

        private void InsertedAction_PaymentOfflineDB(Merchant merchant)
        {
            using (var c = new PaymentOfflineDataContext())
            {
                var account = new OPPAccount()
                {
                    Active = merchant.Active ?? false,
                    MerchantCode = merchant.Code,
                    Name = merchant.Name,
                    SecurityCode = merchant.SecurityCode,
                    Remark = merchant.Remark,
                    SubmitURL = merchant.SubmitURL
                };
                c.OPPAccounts.Add(account);

                if (merchant.BankAccounts != null || merchant.BankAccounts.Count > 0)
                {
                    merchant.BankAccounts.ToList().ForEach(x =>
                    {
                        if (!c.OPPBanks.Any(y => y.Code == x.BankCode))
                            c.OPPBanks.Add(new OPPBank() { Code = x.BankCode, MapCode = x.BankCode, Name = x.BankCode });

                        if (!c.OPPCurrencies.Any(y => y.Code == x.CurrencyCode))
                            c.OPPCurrencies.Add(new OPPCurrency() { Code = x.CurrencyCode, MapCode = x.CurrencyCode, Name = x.CurrencyCode });

                    });
                }
                c.SaveChanges();
            }
        }

        #endregion
    }


    namespace Metadata
    {
        public abstract class MetaMerchant
        {

            public int ID { get; set; }

            [MyRequired]

            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            [Display(Order = 10000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "Name")]
            public string Name { get; set; }


            [MyRequired]
            
            [FilterUIHint("Contains")]
            [AllowUpdateColumn(false)]
            [Display(Order = 20000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "Code")]
            public string Code { get; set; }


            [MyRequired]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 30000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "SecurityCode")]
            public string SecurityCode { get; set; }


            [MyRequired]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 35000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "SubmitURL")]
            public string SubmitURL { get; set; }



            [MyRequired]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 37500000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "ResponseURL")]
            public string ResponseURL { get; set; }




            [Display(Order = 40000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 50000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "Remark")]
            public string Remark { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 60000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "Timezone")]
            public virtual Timezone Timezone { get; set; }
            public Nullable<int> TimeZoneOffset { get; set; }



            [Display(Order = 70000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "BankAccounts")]
            public virtual ICollection<BankAccount> BankAccounts { get; set; }



            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 80000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 90000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 100000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 110000000, ResourceType = typeof(Resources.OPGMerchantResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }













            [ScaffoldColumn(false)]
            public virtual Nation Nation { get; set; }
            public string NationCode { get; set; }




            [ScaffoldColumn(false)]
            public string Province { get; set; }




            [ScaffoldColumn(false)]
            public string City { get; set; }




            [ScaffoldColumn(false)]
            public string Address { get; set; }



            [ScaffoldColumn(false)]
            public string ZipCode { get; set; }



            [ScaffoldColumn(false)]
            public string Email { get; set; }



            [ScaffoldColumn(false)]
            public string ContactNumber { get; set; }



            [ScaffoldColumn(false)]
            public string FaxNumber { get; set; }




            [ScaffoldColumn(false)]
            public string LanguageCode { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }



        }
    }
}