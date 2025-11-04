namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    [LocalizeDisplayName(ResourceType = typeof(Resources.DepositResource), Name = "Deposit")]
    [AllowDelete(false)]
    [AllowInsert(Authorizations.Admin_OfflineDeposit_CreateOfflineDeposit)]
    [AllowUpdate(Authorizations.Admin_OfflineDeposit_ApproveRejectOfflineDeposit)]
    [MetadataType(typeof(MetaDeposit))]
    public partial class Deposit : IAuditable, IEntityInsertable, IEntityUpdatable
    {
        public override string ToString()
        {
            return this.ID.ToString("{0:000000}");
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            // Create a Payment Instance
            using (var c = new BackOfficeGameCenterDataContext())
            {
                var status = c.PaymentStatuses.Find("Created");
                var paymentAccount = c.PaymentAccounts.Where(x =>
                    //x.Sites.Any(y => y.Name == this.SiteName)
                1 == 1
                && x.SupportFundIn == true
                && x.Active == true
                && x.PaymentProviderCode == "Offline"
                && x.Name == this.DepositAccountName
                ).FirstOrDefault();

                if (paymentAccount == null)
                    throw new InvalidOperationException("Payment Account cannot be found!");

                var fi = new FundInPayment()
                {
                    Amount = this.Amount,
                    BankCode = this.BankCode,
                    TransactionDate = this.TransactionDate,
                    CurrencyCode = this.CurrencyCode,
                    Fee = 0,
                    SiteName = this.SiteName,
                    MemberID = this.MemberID,
                    ReturnURLBack = null,
                    ReturnURLFront = null,
                    UID = null,
                    PaymentAccount = paymentAccount,
                    PaymentAccountID = paymentAccount.ID,
                    PaymentStatusCode = "Created",
                    PaymentStatus = status,
                };

                c.Payments.Add(fi);
                c.SaveChanges();

                var paymentID = fi.ID;
                this.PaymentID = paymentID;
            }
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            UpdateAction();
        }

        private void UpdateAction()
        {
            var statusCode = (this.DepositStatusCode == "Approved" || this.DepositStatusCode == "Success") ? "Done" : "Pending";

            using (var c = new BackOfficeGameCenterDataContext())
            {
                var status = c.PaymentStatuses.Find(statusCode);

                var payment = c.Payments.Find(this.PaymentID);

                payment.PaymentStatus = status;
                payment.PaymentStatusCode = statusCode;
                c.SaveChanges();
            }
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            //throw new NotImplementedException();
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            UpdateAction();
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaDeposit
        {
            #region Properties

            [ScaffoldColumn(true)]
            [HideColumnIn(PageTemplate.Insert)]
            [DisplayFormat(DataFormatString = "{0:000000}")]
            [Display(Order = 10000000, ResourceType = typeof(Resources.DepositResource), Name = "ID")]
            public long ID { get; set; }

            [MyRequired]
            [UIHint("ForeignKeyText", null
            , UIHintParams.ForeignKeyTextPropertyName, "Code")]
            [FilterUIHint("ForeignKeyMultipleWhere", null
            , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [AllowUpdateColumn(false)]
            [Display(Order = 11000000, ResourceType = typeof(Resources.DepositResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }

            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 12000000, ResourceType = typeof(Resources.DepositResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }

            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 13000000, ResourceType = typeof(Resources.DepositResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [MyRequiredSelect]
            [Display(Order = 14000000, ResourceType = typeof(Resources.DepositResource), Name = "DepositStatus")]
            public virtual DepositStatus DepositStatus { get; set; }
            public string DepositStatusCode { get; set; }

            [CurrencyFormat]
            [AllowUpdateColumn(false)]
            [FilterUIHint("NumberRange")]
            [MyRequired]
            [Display(Order = 14100000, ResourceType = typeof(Resources.DepositResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }

            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 15000000, ResourceType = typeof(Resources.DepositResource), Name = "DepositMethod")]
            public virtual DepositMethod DepositMethod { get; set; }
            public string DepositMethodCode { get; set; }

            //[MyRequired]
            //[AllowUpdateColumn(false)]
            [Display(Order = 15100000, ResourceType = typeof(Resources.DepositResource), Name = "DepositBankAccount")]
            public virtual DepositBankAccount DepositBankAccount { get; set; }
            public Nullable<int> DepositBankAccountID { get; set; }

            [MyRequired]
            //[DisplayFormat(DataFormatString="{0:yyyy-MM-dd hh:mm:ss tt}")]
            //[HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [UIHint("Datetime", null
            , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 16000000, ResourceType = typeof(Resources.DepositResource), Name = "DepositDate")]
            public Nullable<System.DateTime> DepositDate { get; set; }


            [HideColumnIn(PageTemplate.List)]
            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 18000000, ResourceType = typeof(Resources.DepositResource), Name = "DepositAccount")]
            public virtual DepositAccount DepositAccount { get; set; }
            public string DepositAccountName { get; set; }

            //[MyRequired]
            //[ScaffoldColumn(false)]
            //[AllowUpdateColumn(false)]
            //[Display(Order = 35000000, ResourceType = typeof(Resources.DepositResource), Name = "CustomerID")]
            //public string CustomerID { get; set; }

            [UIHint("ForeignKeyText", null
            , UIHintParams.ForeignKeyTextPropertyName, "ID")]
            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Insert)]
            [Display(Order = 20000000, ResourceType = typeof(Resources.DepositResource), Name = "Payment")]
            public virtual FundInPayment FundInPayment { get; set; }
            public Nullable<long> PaymentID { get; set; }

            //[Display(Order = 30000000, ResourceType = typeof(Resources.DepositResource), Name = "BankAccount")]
            //public virtual DepositBankAccount DepositBankAccount { get; set; }
            //public Nullable<int> DepositBankAccountID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 21000000, ResourceType = typeof(Resources.DepositResource), Name = "VerificationCode")]
            public string VerificationCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 22000000, ResourceType = typeof(Resources.DepositResource), Name = "Branch")]
            public string Branch { get; set; }

            [MyRequiredSelect]
            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [Display(Order = 24000000, ResourceType = typeof(Resources.DepositResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            //[MyRequired]
            [Display(Order = 70000000, ResourceType = typeof(Resources.DepositResource), Name = "BankAccountName")]
            public string BankAccountName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            //[MyRequired]
            [Display(Order = 80000000, ResourceType = typeof(Resources.DepositResource), Name = "BankAccountNumber")]
            public string BankAccountNumber { get; set; }

            [FilterUIHint("Contains")]
            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [MyRequired]
            [Display(Order = 90000000, ResourceType = typeof(Resources.DepositResource), Name = "BankRefID")]
            public string BankRefID { get; set; }

            //[ScaffoldColumn(false)]
            //[Display(Order = 91000000, ResourceType = typeof(Resources.DepositResource), Name = "RefID")]
            //public string RefID { get; set; }

            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 117000000, ResourceType = typeof(Resources.DepositResource), Name = "CustomerRemarks")]
            public string CustomerRemarks { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 125000000, ResourceType = typeof(Resources.DepositResource), Name = "UpdateRemarks")]
            public string UpdateRemarks { get; set; }

            [MyRequired]
            [DisplayFormat(DataFormatString="{0:yyyy-MM-dd hh:mm:ss tt}")]
            //[HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(Authorizations.Admin_OfflineDeposit_ApproveRejectOfflineDeposit)]
            [UIHint("Datetime", null
            , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 129000000, ResourceType = typeof(Resources.DepositResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }

            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 130000000, ResourceType = typeof(Resources.DepositResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 140000000, ResourceType = typeof(Resources.DepositResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 150000000, ResourceType = typeof(Resources.DepositResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 160000000, ResourceType = typeof(Resources.DepositResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            #endregion

        }
    }
}
