using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Constants.Reports
{
    public static partial class PermissionCodes
    {
        #region Finance

        #region Direct Purchase
        public const string ManageFinanceReportDirectPurchase = "MANAGE_FINANCE_REPORT_DIRECT_PURCHASE";
        
        #endregion 
        
        #region Sales Register
        public const string ManageFinanceReportSalesRegister = "MANAGE_FINANCE_REPORT_SALES_REGISTER";

        #endregion
        #region Purchase Register
        public const string ManageFinanceReportPurchaseRegister = "MANAGE_FINANCE_REPORT_PURCHASE_REGISTER";

        #endregion

        #region Freight Register
        public const string ManageFinanceReportFreightRegister = "MANAGE_FINANCE_REPORT_FREIGHT_REGISTER";
        
        #endregion

        #endregion
    }
}
