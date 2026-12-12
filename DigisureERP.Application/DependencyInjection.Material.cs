using DigisureERP.Application.Services.Reports.Material;
using Microsoft.Extensions.DependencyInjection;
using MaterialActivityService = DigisureERP.Application.Services.MATERIAL.Activity;
using MaterialService = DigisureERP.Application.Services.Material.Master;
using MaterialReportService = DigisureERP.Application.Services.Reports.Material;

namespace DigisureERP.Application;

public static partial class DependencyInjection
{
    static partial void AddMaterialServices(IServiceCollection services)
    {

        #region Master
        services.AddScoped<MaterialService.PlantService>();
        services.AddScoped<MaterialService.Material_EmployeeService>();
        services.AddScoped<MaterialService.DepartmentService>();
        services.AddScoped<MaterialService.SectionService>();
        services.AddScoped<MaterialService.StationService>();
        services.AddScoped<MaterialService.CCentreService>();
        // == Added By Nitesh 26.06.2026
        services.AddScoped<MaterialService.ExpenseTypeService>();
        services.AddScoped<MaterialService.SubStoreService>();
        services.AddScoped<MaterialService.LocationService>();
        // == Added By Nitesh 27.06.2026

        services.AddScoped<MaterialService.UomService>();
        services.AddScoped<MaterialService.EnquiryConfigurationService>();
        services.AddScoped<MaterialService.EnquiryPdfTermsService>();

        //============================================================================ START
        //== AUTHOR NAME : YOGRAJ VERMA     <<==>> CREATE DATE : 06 Jul 2026        
        //==================================================================================
        services.AddScoped<MaterialService.DepartmentBudgetService>();
        services.AddScoped<MaterialService.ServiceCategoryService>();
        services.AddScoped<MaterialService.StatesService>();
        services.AddScoped<MaterialService.Material_SupplierService>();
        services.AddScoped<MaterialService.Material_ItemService>();
        services.AddScoped<MaterialService.Material_CategoryService>();
        services.AddScoped<MaterialService.MGroupService>();
        services.AddScoped<MaterialService.IGroupService>();
        services.AddScoped<MaterialService.TermService>();
        services.AddScoped<MaterialService.RepCodeService>();
        //============================================================================ END


        // == Added By Nitesh on 04.07.2026
        services.AddScoped<MaterialService.BudgetHeadService>();
        // == Added By Nitesh on 06.07.2026
        services.AddScoped<MaterialService.ParameterService>();
        // == Added By Nitesh on 06.07.2026

        // == Added By Gaurav on 28.09.2026
        services.AddScoped<MaterialService.OrderTypeService>();

        services.AddScoped<MaterialService.TransferTypeService>();


        #endregion


        #region Activity

        services.AddScoped<MaterialActivityService.SupItemService>();
        services.AddScoped<MaterialActivityService.QualityService>();
        services.AddScoped<MaterialActivityService.BudgetService>();
        services.AddScoped<MaterialActivityService.EnquiryService>();
        services.AddScoped<MaterialActivityService.QuotationService>();

        #endregion


        #region Report 
        services.AddScoped<MaterialReportService.MaterialReportService>();
        #endregion
    }
}