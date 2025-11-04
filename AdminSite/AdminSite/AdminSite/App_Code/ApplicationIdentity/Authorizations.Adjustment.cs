using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Adjustment_CreateAdjustment")]
        public const string Admin_Site_Adjustment_CreateAdjustment = "Admin_Site_Adjustment_CreateAdjustment";


        [ApplicableRole(Selectable = true, Description = "Admin_Site_Adjustment_ApproveRejectAdjustment")]
        public const string Admin_Site_Adjustment_ApproveRejectAdjustment = "Admin_Site_Adjustment_ApproveRejectAdjustment";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Adjustment_ViewAdjustment")]
        public const string Admin_Site_Adjustment_ViewAdjustment = "Admin_Site_Adjustment_ViewAdjustment";



    }


