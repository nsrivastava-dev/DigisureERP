using MaterialInterface = DigisureERP.Application.Interfaces.Material.Master;
using MaterialActivityInterface = DigisureERP.Application.Interfaces.MATERIAL.Activity;
using MaterialRepository = DigisureERP.Infrastructure.Repositories.Material.Master;
using MaterialActivityRepository = DigisureERP.Infrastructure.Repositories.MATERIAL.Activity;
using DigisureERP.Domain.Entities.Material.Master;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{
    #region Master
    public MaterialInterface.IPlantRepository Plant { get; private set; } = null!;
    public MaterialInterface.IMaterialEmployeeRepository MaterialEmployee { get; private set; } = null!;

    public MaterialInterface.IDepartmentRepository Departments { get; private set; } = null!;

    public MaterialInterface.ISectionRepository Sections { get; private set; } = null!;

    public MaterialInterface.IStationRepository Stations { get; private set; } = null!;

    public MaterialInterface.ICCentreRepository CCentres { get; private set; } = null!;

    // == Added By Nitesh on 26.06.2026
    public MaterialInterface.IExpenseTypeRepository ExpenseType { get; private set; } = null!;
    public MaterialInterface.ISubStoreRepository SubStore { get; private set; } = null!;
    public MaterialInterface.ILocationRepository Location { get; private set; } = null!;
    // == Added By Nitesh on 27.06.2026
    public MaterialInterface.IUomRepository Uom { get; private set; } = null!;
    public MaterialInterface.IEnquiryConfigurationRepository EnquiryConfiguration { get; private set; } = null!;
    public MaterialInterface.IEnquiryPdfTermsRepository EnquiryPdfTerms { get; private set; } = null!;

    //============================================================================ START
    //== AUTHOR NAME : YOGRAJ VERMA     <<==>> CREATE DATE : 06 Jul 2026        
    //==================================================================================
    public MaterialInterface.IDepartmentBudgetRepository departmentbudget { get; private set; } = null!;
    public MaterialInterface.IServiceCategoryRepository servicecategory { get; private set; } = null!;
    public MaterialInterface.IStatesRepository states { get; private set; } = null!;
    public MaterialInterface.IMaterialSupplierRepository materialSupplier { get; private set; } = null!;
    public MaterialInterface.IMaterialItemRepository materialItem { get; private set; } = null!;
    public MaterialInterface.IMaterialCategoryRepository materialCategory { get; private set; } = null!;
    public MaterialInterface.IMGroupRepository mgroup { get; private set; } = null!;
    public MaterialInterface.IIGroupRepository igroup { get; private set; } = null!;
    public MaterialInterface.ITermRepository term { get; private set; } = null!;
    public MaterialInterface.IRepCodeRepository repcode { get; private set; } = null!;
    //============================================================================ END

    // == Added By Nitesh on 04.07.2026
    public MaterialInterface.IBudgetHeadRepository budgetHead { get; private set; } = null!;

    // == Added By Nitesh on 06.07.2026
    public MaterialInterface.IParameterRepository parameter { get; private set; } = null!;
    // == Added By Nitesh on 06.07.2026

    // == Added By Gaurav on 28.09.2026
    public MaterialInterface.IOrderTypeRepository OrderType{ get; private set; } = null!;

    public MaterialInterface.ITransferTypeRepository transferType { get; private set; } = null!;

    #endregion

    #region Activity
    public MaterialActivityInterface.ISupItemRepository supitem { get; private set; } = null!;
    public MaterialActivityInterface.IQualityRepository quality { get; private set; } = null!;
    public MaterialActivityInterface.IBudgetRepository budget { get; private set; } = null!;
    public MaterialActivityInterface.IEnquiryRepository enquiry { get; private set; } = null!;
    #endregion
    partial void InitializeMaterialRepositories()
    {
        #region Master
        Plant = new MaterialRepository.PlantRepository(_ctx);

        MaterialEmployee = new MaterialRepository.Material_EmployeeRepository(_ctx);

        Departments = new MaterialRepository.DepartmentRepository(_ctx);

        Sections = new MaterialRepository.SectionRepository(_ctx);

        Stations = new MaterialRepository.StationRepository(_ctx);

        CCentres = new MaterialRepository.CCentreRepository(_ctx);

        // == Added By Nitesh on 26.06.2026
        ExpenseType = new MaterialRepository.ExpenseTypeRepository(_ctx);
        SubStore = new MaterialRepository.SubStoreRepository(_ctx);
        Location = new MaterialRepository.LocationRepository(_ctx);
        // == Added By Nitesh on 27.06.2026
        Uom = new MaterialRepository.UomRepository(_ctx);
        EnquiryPdfTerms = new MaterialRepository.EnquiryPdfTermsRepository(_ctx);
        EnquiryConfiguration = new MaterialRepository.EnquiryConfigurationRepository(_ctx);
        // == Added By Nitesh on 04.07.2026
        budgetHead = new MaterialRepository.BudgetHeadRepository(_ctx);
        // == Added By Nitesh on 06.07.2026
        parameter = new MaterialRepository.ParameterRepository(_ctx);
         // == Added By Nitesh on 06.07.2026


         // == Added By Nitesh on 28.09.2026
        OrderType = new MaterialRepository.OrderTypeRepository(_ctx);

        transferType = new MaterialRepository.TransferTypeRepository(_ctx);


        //============================================================================ START
        //== AUTHOR NAME : YOGRAJ VERMA     <<==>> CREATE DATE : 06 Jul 2026        
        //==================================================================================
        departmentbudget = new MaterialRepository.DepartmentBudgetRepository(_ctx);
        servicecategory = new MaterialRepository.ServiceCategoryRepository(_ctx);
        states = new MaterialRepository.StatesRepository(_ctx);
        materialSupplier = new MaterialRepository.Material_SupplierRepository(_ctx);
        materialItem = new MaterialRepository.Material_ItemRepository(_ctx);
        materialCategory = new MaterialRepository.Material_CategoryRepository(_ctx);
        mgroup = new MaterialRepository.MGroupRepository(_ctx);
        igroup = new MaterialRepository.IGroupRepository(_ctx);
        term = new MaterialRepository.TermRepository(_ctx);
        repcode = new MaterialRepository.RepCodeRepository(_ctx);
        //============================================================================ END

        #endregion

        #region Activity
        supitem = new MaterialActivityRepository.SupItemRepository(_ctx);
        quality = new MaterialActivityRepository.QualityRepository(_ctx);
        budget = new MaterialActivityRepository.BudgetRepository(_ctx);
        enquiry = new MaterialActivityRepository.EnquiryRepository(_ctx);
        #endregion


    }
}