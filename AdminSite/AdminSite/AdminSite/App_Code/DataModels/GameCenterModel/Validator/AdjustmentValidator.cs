using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

using DynamicData;

/// <summary>
namespace DataModels.GameCenterModel.Validators
{

    public class RefTableValidator
    {
        
    }
    public class AdjustmentValidator
    {
        private static bool VerifyRefTableRefID(string refTableName, long refID)
        {
            //Global.MetaModels
            var model = Global.MetaModels["GameCenter"];
            var refTable = model.GetTable("RefTables").GetTableObject(refTableName) as RefTable;
            var table = model.GetTable(refTable.PluralizeName);
            return table.GetTableObject(refID.ToString()) != null;
        }
        public static ValidationResult ValidateRefTableRefID(Adjustment adjustment, ValidationContext context)
        {

            if (String.IsNullOrEmpty(adjustment.RefTableName) && adjustment.RefID == null)
                return ValidationResult.Success;

            if (!string.IsNullOrEmpty(adjustment.RefTableName) && adjustment.RefID == null)
                return new ValidationResult(Resources.AdjustmentResource.Validation_ValidateRefTableNotNullRefIDNull, new List<string>() { "RefID" });

            if (string.IsNullOrEmpty(adjustment.RefTableName) && adjustment.RefID != null)
                return new ValidationResult(Resources.AdjustmentResource.Validation_ValidateRefIDNotNullRefTableNull, new List<string>() { "RefTable" });


            if(!VerifyRefTableRefID(adjustment.RefTableName, adjustment.RefID.Value))
                return new ValidationResult(Resources.AdjustmentResource.Validation_ValidateRefIDNotFound, new List<string>() { "RefID" });

            return ValidationResult.Success;

        }
    } 
}
