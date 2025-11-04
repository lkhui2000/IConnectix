using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Authorizations
/// </summary>
public partial class Authorizations
{


    [ApplicableRole(Selectable = true, Description = "Admin_OfflineDeposit_CreateOfflineDeposit")]
    public const string Admin_OfflineDeposit_CreateOfflineDeposit = "Admin_OfflineDeposit_CreateOfflineDeposit";

    [ApplicableRole(Selectable = true, Description = "Admin_OfflineDeposit_ApproveRejectOfflineDeposit")]
    public const string Admin_OfflineDeposit_ApproveRejectOfflineDeposit = "Admin_OfflineDeposit_ApproveRejectOfflineDeposit";


    //[ApplicableRole(Selectable = true, Description = "Admin_OfflineDeposit_ViewOfflineDeposit")]
    //public const string Admin_OfflineDeposit_ViewOfflineDeposit = "Admin_OfflineDeposit_ViewOfflineDeposit";

}