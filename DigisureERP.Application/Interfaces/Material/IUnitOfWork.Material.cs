using MaterialInterface = DigisureERP.Application.Interfaces.Material.Master;
using MaterialActivityInterface = DigisureERP.Application.Interfaces.MATERIAL.Activity;

namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork
{
    #region Material

    #region Master

    MaterialInterface.IPlantRepository Plant { get; }
    MaterialInterface.IMaterialEmployeeRepository MaterialEmployee { get; }
    MaterialInterface.IDepartmentRepository Departments { get; }

    // == Added By Nitesh on 25.06.2026
    MaterialInterface.ISectionRepository Sections { get; }
    MaterialInterface.IStationRepository Stations { get; }
    MaterialInterface.ICCentreRepository CCentres { get; }
    // == Added By Nitesh on 26.06.2026
    MaterialInterface.IExpenseTypeRepository ExpenseType { get; }
    MaterialInterface.ISubStoreRepository SubStore { get; }
    MaterialInterface.ILocationRepository Location { get; }

    // == Added By Nitesh on 27.06.2026
    MaterialInterface.IUomRepository Uom { get; }
    MaterialInterface.IEnquiryConfigurationRepository EnquiryConfiguration { get; }
    MaterialInterface.IEnquiryPdfTermsRepository EnquiryPdfTerms { get; }


    //============================================================================ START
    //== AUTHOR NAME : YOGRAJ VERMA     <<==>> CREATE DATE : 06 Jul 2026        
    //==================================================================================
    MaterialInterface.IDepartmentBudgetRepository departmentbudget { get; }
    MaterialInterface.IServiceCategoryRepository servicecategory { get; }
    MaterialInterface.IStatesRepository states { get; }
    MaterialInterface.IMaterialSupplierRepository materialSupplier { get; }
    MaterialInterface.IMaterialItemRepository materialItem { get; }
    MaterialInterface.IMaterialCategoryRepository materialCategory { get; }
    MaterialInterface.IMGroupRepository mgroup { get; }
    MaterialInterface.IIGroupRepository igroup { get; }
    MaterialInterface.ITermRepository term { get; }
    MaterialInterface.IRepCodeRepository repcode { get; }
    //============================================================================ END
    // == Added By Nitesh on 04/07/2026
    MaterialInterface.IBudgetHeadRepository budgetHead { get; }


    // == Added By Nitesh on 06/07/2026
    MaterialInterface.IParameterRepository parameter { get; }

    // == Added By Nitesh on 06/07/2026

    MaterialInterface.IOrderTypeRepository OrderType { get; }

    MaterialInterface.ITransferTypeRepository transferType { get; }




    #endregion


    #region Activity
    MaterialActivityInterface.ISupItemRepository supitem { get; }
    MaterialActivityInterface.IBudgetRepository budget { get; }
    MaterialActivityInterface.IEnquiryRepository enquiry { get; }

    #endregion
    #endregion
}