namespace DigisureERP.Domain.Constants;

public static partial class PermissionCodes
{
    #region Master

    public const string ManagePlant = "MANAGE_MATERIAL_PLANT";

    public const string ManageMaterialCostSetup = "MANAGE_MASTERIAL_COST_SETUP";

    public const string ManageMaterialDepartment = "MANAGE_MATERIAL_DEPARTMENT";

    public const string ManageMaterialSection = "MANAGE_MATERIAL_SECTION";
    // == Added By Nitesh 26.06.2026
    public const string ManageMaterialExpenseType = "MANAGE_MATERIAL_EXPENSE_TYPE";
    public const string ManageMaterialSubStore = "MANAGE_MATERIAL_SUB_STORE";
    public const string ManageMaterialLocation = "MANAGE_MATERIAL_LOCATION";

    // == Added By Nitesh 27.06.2026
    public const string ManageMaterialUom = "MANAGE_MATERIAL_UOM";
    public const string ManageSalesTermAndCondition = "MANAGE_SALES_TERM_AND_CONDITION";
    public const string ManageMaterialReportMaster = "MANAGE_MATERIAL_REPORT_MASTER";
    public const string ManageMaterialInventoryGroup = "MANAGE_MATERIAL_INVENTORY_GROUP";
    public const string ManageMaterialMainGroup = "MANAGE_MATERIAL_MAIN_GROUP";
    public const string ManageMaterialCategory = "MANAGE_MATERIAL_CATEGORY";
    public const string ManageMaterialItem = "MANAGE_MATERIAL_ITEM";
    public const string ManageMaterialSupplier = "MANAGE_MATERIAL_SUPPLIER";
    public const string ManageMaterialState = "MANAGE_MATERIAL_STATE";
    public const string ManageMaterialServiceCategory = "MANAGE_MATERIAL_SERVICE_CATEGORY";
    public const string ManageMaterialDepartmentBudget = "MANAGE_MATERIAL_DEPARTMENT_BUDGET";

    // == Added By Nitesh on 04.07.2026
    public const string ManageMaterialBudgetHead = "MANAGE_MATERIAL_BUDGET_HEAD";
    // == Added By Nitesh on 06.07.2026
    public const string ManageMaterialParameter = "MANAGE_MATERIAL_PARAMETER";
      // == Added By Nitesh on 06.07.2026
    public const string ManageMaterialTransferType = "MANAGE_MATERIAL_TRANSFER_TYPE";
      // == Added By GAURAV on 28.09.2026
    public const string ManageMaterialOrderType = "MANAGE_MATERIAL_ORDER_TYPE";


    #endregion

    #region Activity
    public const string ManageMaterialSupplierItem = "MANAGE_MATERIAL_SUPPLIER_ITEM";
    public const string ManageMaterialQaulityDetail = "MANAGE_MATERIAL_QAULITY_DETAIL";
    public const string ManageMaterialBudgetEntry = "MANAGE_MATERIAL_BUDGET_ENTRY";
    public const string ManageMaterialEnquiryEntry = "MANAGE_MATERIAL_ENQUIRY";
    #endregion
}