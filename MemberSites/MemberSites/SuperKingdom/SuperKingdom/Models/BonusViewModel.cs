using System.Collections.Generic;

namespace SuperKingdom.Models
{
    public class BonusViewModel
    {
        public List<BonusItem> BonusList { get; set; }

        public string SelectedRadioButton { get; set; }

        public decimal amountApply { get; set; }

        public string walletApply { get; set; }

        public int bonusIdApply { get; set; }
    }

    public class BonusItem
    {
        public int ID { get; set; }

        public string Title { get; set; }

        public string ControlName { get; set; }

        public decimal MinAccept { get; set; }

        public decimal MaxGiving { get; set; }

        public decimal GivingRate { get; set; }
    }

    public class MemberBonusByVendorModel
    {
        public int MemberID { get; set; }

        public string VendorName { get; set; }

        public decimal BonusBalance { get; set; }
    }

    public class MemberBonusReleased
    {
        public long MemberBonusID { get; set; }

        public string BonusRuleID { get; set; }

        public string BonusGiven { get; set; }

        public string AppliedDate { get; set; }

        public string Account { get; set; }

        public string Status { get; set; }

        public string BonusName { get; set; }
    }

    public class MemberBonusHistoryModel
    {
        public string BonusRuleID { get; set; }

        public string PlayerBonusID { get; set; }

        public string BonusGiven { get; set; }

        public string AppliedDate { get; set; }

        public string ExpiredDate { get; set; }

        public string UpdatedDate { get; set; }

        public string ReleaseType { get; set; }

        public string ReleaseTypeValue { get; set; }

        public bool IsClaimable { get; set; }

        public string Status { get; set; }

        public string BonusStatusID { get; set; }

        public string BonusCategoryID { get; set; }

        public string ReleaseTValue { get; set; }

        public string BonusReleaseTypeID { get; set; }

        public string BonusName { get; set; }

        public bool IsCancelable { get; set; }
    }
}