using MaterialInterface = DigisureERP.Application.Interfaces.Material.Master;
using MaterialActivityInterface = DigisureERP.Application.Interfaces.MATERIAL.Activity;
using MaterialRepository = DigisureERP.Infrastructure.Repositories.Material.Master;
using MaterialActivityRepository = DigisureERP.Infrastructure.Repositories.MATERIAL.Activity;

using MaterialReportInterface = DigisureERP.Application.Interfaces.Reports.Material;
using MaterialReportsRepository = DigisureERP.Infrastructure.Repositories.Reports.Material;

using Microsoft.Extensions.DependencyInjection;

namespace DigisureERP.Infrastructure;

public static partial class DependencyInjection
{
    static partial void AddMaterialServices(IServiceCollection services)
    {
        #region Master
        services.AddScoped<
            MaterialInterface.IPlantRepository,
            MaterialRepository.PlantRepository>();

        services.AddScoped<
        MaterialInterface.IMaterialEmployeeRepository, 
        MaterialRepository.Material_EmployeeRepository>();

        services.AddScoped<
            MaterialInterface.IDepartmentRepository,
            MaterialRepository.DepartmentRepository>();

        services.AddScoped<
            MaterialInterface.ISectionRepository,
            MaterialRepository.SectionRepository>();

        services.AddScoped<
            MaterialInterface.IStationRepository,
            MaterialRepository.StationRepository>();

        services.AddScoped<
            MaterialInterface.ICCentreRepository,
            MaterialRepository.CCentreRepository>();

        //== Added By Nitesh on 26.06.2026
        services.AddScoped<
            MaterialInterface.IExpenseTypeRepository,
            MaterialRepository.ExpenseTypeRepository>();
        
        services.AddScoped<
            MaterialInterface.ISubStoreRepository,
            MaterialRepository.SubStoreRepository>();
        
        services.AddScoped<
            MaterialInterface.ILocationRepository,
            MaterialRepository.LocationRepository>();

        // ==  Added By Nitesh on 27.06.2026
        services.AddScoped<
            MaterialInterface.IUomRepository,
            MaterialRepository.UomRepository>();

        // ==  Added By Nitesh on 04.07.2026
        services.AddScoped<
            MaterialInterface.IBudgetHeadRepository,
            MaterialRepository.BudgetHeadRepository>();
        // ==  Added By Nitesh on 06.07.2026
        services.AddScoped<
            MaterialInterface.IParameterRepository,
            MaterialRepository.ParameterRepository>();
        // ==  Added By Nitesh on 06.07.2026
        services.AddScoped<

            MaterialInterface.ITransferTypeRepository,
            MaterialRepository.TransferTypeRepository>();
        // ==  Added By Gaurav on 28.09.2026
        services.AddScoped<
            MaterialInterface.IOrderTypeRepository,
            MaterialRepository.OrderTypeRepository>();

        services.AddScoped<
           MaterialInterface.IEnquiryConfigurationRepository,
           MaterialRepository.EnquiryConfigurationRepository>();

        services.AddScoped<
           MaterialInterface.IEnquiryPdfTermsRepository,
           MaterialRepository.EnquiryPdfTermsRepository>();





        //============================================================================ START
        //== AUTHOR NAME : YOGRAJ VERMA     <<==>> CREATE DATE : 06 Jul 2026        
        //==================================================================================
        services.AddScoped<MaterialInterface.IDepartmentBudgetRepository, MaterialRepository.DepartmentBudgetRepository>();
        services.AddScoped<MaterialInterface.IServiceCategoryRepository, MaterialRepository.ServiceCategoryRepository>();
        services.AddScoped<MaterialInterface.IStatesRepository, MaterialRepository.StatesRepository>();
        services.AddScoped<MaterialInterface.IMaterialSupplierRepository, MaterialRepository.Material_SupplierRepository>();
        services.AddScoped<MaterialInterface.IMaterialItemRepository, MaterialRepository.Material_ItemRepository>();
        services.AddScoped<MaterialInterface.IMaterialCategoryRepository, MaterialRepository.Material_CategoryRepository>();
        services.AddScoped<MaterialInterface.IMGroupRepository, MaterialRepository.MGroupRepository>();
        services.AddScoped<MaterialInterface.IIGroupRepository, MaterialRepository.IGroupRepository>();
        services.AddScoped<MaterialInterface.ITermRepository, MaterialRepository.TermRepository>();
        services.AddScoped<MaterialInterface.IRepCodeRepository, MaterialRepository.RepCodeRepository>();
        //============================================================================ END

        #endregion

        #region Activity

        services.AddScoped<MaterialActivityInterface.ISupItemRepository, MaterialActivityRepository.SupItemRepository>();
        services.AddScoped<MaterialActivityInterface.IQualityRepository, MaterialActivityRepository.QualityRepository>();
        services.AddScoped<MaterialActivityInterface.IBudgetRepository, MaterialActivityRepository.BudgetRepository>();
        services.AddScoped<MaterialActivityInterface.IEnquiryRepository, MaterialActivityRepository.EnquiryRepository>();
        services.AddScoped<MaterialActivityInterface.IQuotationRepository, MaterialActivityRepository.QuotationRepository>();

        #endregion

        #region Report

        services.AddScoped<MaterialReportInterface.IMaterialReportRepository, MaterialReportsRepository.MaterilReportRepository>();


        #endregion
    }
}