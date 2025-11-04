using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Web;

namespace SuperKingdom.Classes
{
    public static class EnumValue
    {
        public static string ToEnumDescription(this Enum en) //ext method
        {
            Type type = en.GetType();
            MemberInfo[] memInfo = type.GetMember(en.ToString());
            if (memInfo != null && memInfo.Length > 0)
            {
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attrs != null && attrs.Length > 0)
                    return ((DescriptionAttribute)attrs[0]).Description;
            }
            return en.ToString();
        }

        public enum MenuID
        {
            //Deposit Tab ID 100-199
            [Description("在线支付")]
            PG_D_Online = 100,
            [Description("网银充值")]
            PG_D_Offline = 101,
            [Description("网银充值")]
            PG_D_Offline_Verify = 102,
            [Description("英雄榜")]
            PG_D_Promo = 103,

            //Withdrawal Tab ID 200-299
            [Description("申请提款")]
            PG_W_Withdrawal = 200,
            [Description("绑定银行")]
            PG_W_BankAcc = 201,

            //Transfer Tab ID 300-399
            [Description("资金转账")]
            PG_T_Transfer = 300,

            //History Tab ID 400-499
            [Description("存款记录")]
            PG_H_Deposit = 400,
            [Description("提款记录")]
            PG_H_Withdrawal = 401,
            [Description("转账记录")]
            PG_H_Transfer = 402,
            [Description("主账户资金变动")]
            PG_H_MainWallet = 403,
            [Description("账户调整")]
            PG_H_Adjustment = 404,
            [Description("救济记录")]
            PG_H_RainyDay = 405,
            [Description("红利记录")]
            PG_H_Bonus = 406,
            [Description("返水记录")]
            PG_H_Rebate = 407,

            //Profile Tab ID 500-599
            [Description("基本消息")]
            PG_P_Detail = 500,
            [Description("密码修改")]
            PG_P_ChangePwd = 501,
            [Description("站内消息")]
            PG_P_MsgCenter = 502,

            //RoyaltyPayout Tab ID 600-699
            [Description("总账户")]
            PG_RP_Main = 600,
            [Description("总红利")]
            PG_RP_Bonus = 601
        
           
        

        }
    }
  
}