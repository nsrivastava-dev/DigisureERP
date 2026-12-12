using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
//==============================Application@Services==========================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.Services.HRMS.Master;
public class EmployeeService
{
    #region Initialization
    private readonly IEmployeeRepository _repo;
    public EmployeeService(IEmployeeRepository repo) => _repo = repo;
    #endregion

    #region GetExportDataAsync
    public async Task<List<HRMS_EmployeeExportRow>> GetExportDataAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new HRMS_EmployeeExportRow
        {
            EmployeeCode = x.ECode,
            FirstName = x.EFirstName,
            MiddleName = x.EMiddleName,            
        }).ToList();
    }
    #endregion

    #region GetLookupAsync
    public async Task<List<HRMS_EmployeeLookupDto>> GetLookupAsync()
    {
        var employees = await _repo.GetAllAsync();

        return employees
            .OrderBy(x => x.ECode)
            .Select(x => new HRMS_EmployeeLookupDto
            {
                id = x.ECode,
                name = x.EName
            })
            .ToList();
    }
    #endregion

    #region GetAllAsync
    public async Task<IEnumerable<HRMS_EmployeeDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(MapToDto);
    #endregion

    #region GetByIdAsync
    public async Task<HRMS_EmployeeDto?> GetByIdAsync(string id)
    {
        var row = await _repo.GetByIdAsync(id);
        return row is null ? null : MapToDto(row);
    }
    #endregion

    #region CreateAsync

    public async Task<CommonResponse> CreateAsync(HRMS_CreateEmployeeDto dto)
    {
       var response = new CommonResponse();
       try
        {
          var entity = new Employee
           {
            ECode = dto.ECode,
            EFirstName = dto.EFirstName,
            EMiddleName = dto.EMiddleName,
            ELastName = dto.ELastName,
            EFather = dto.EFather,
            EMother = dto.EMother,
            EDob = dto.EDob,
            EDoj = dto.EDoj,
            EConDate = dto.EConDate,
            EDor = dto.EDor,
            EPadd = dto.EPadd,
            ECadd = dto.ECadd,
            ESection = dto.ESection,
            EGrade = dto.EGrade,
            EBasic = dto.EBasic,
            ENominee1 = dto.ENominee1,
            ENominee2 = dto.ENominee2,
            ERelationship1 = dto.ERelationship1,
            ERelationship2 = dto.ERelationship2,
            EPanNo = dto.EPanNo,
            EAccount = dto.EAccount,
            ECategory = dto.ECategory,
            EDesig = dto.EDesig,
            EPayMode = dto.EPayMode,
            ENominee1Dob = dto.ENominee1Dob,
            ENominee2Dob = dto.ENominee2Dob,
            EShare1 = dto.EShare1,
            //EShare2 = dto.EShare2,
            EPensionMember = dto.EPensionMember,
            EFamilyPensionNo = dto.EFamilyPensionNo,
            EPfEmpOp = dto.EPfEmpOp,
            EPfErOp = dto.EPfErOp,
            EPfOpDate = dto.EPfOpDate,
            EPfClosDate = dto.EPfClosDate,
            ESex = dto.ESex,
            EPliNumber = dto.EPliNumber,
            EWeeklyOff = dto.EWeeklyOff,
            EOverTime = dto.EOverTime,
            EOverTimeRate = dto.EOverTimeRate,
            EMarried = dto.EMarried,
            EDom = dto.EDom,
            EPlaceBirth = dto.EPlaceBirth,
            EBloodGroup = dto.EBloodGroup,
            EReligion = dto.EReligion,
            ECaste = dto.ECaste,
            ECardNumber = dto.ECardNumber,
            EPhoto = dto.EPhoto,
            ESeasonal = dto.ESeasonal,
            EReliever = dto.EReliever,
            ESkillType = dto.ESkillType,
            EClass = dto.EClass,
            ELock = dto.ELock,
            EExpDate = dto.EExpDate,
            ERegisterNo = dto.ERegisterNo,
            EGratuityPolicyNo = dto.EGratuityPolicyNo,
            ESaAcCode = dto.ESaAcCode,
            ELoanAcCode = dto.ELoanAcCode,
            EDetailHeadCode = dto.EDetailHeadCode,
            ECcCode = dto.ECcCode,
            ETdsAcCode = dto.ETdsAcCode,
            EServiceLeaveDate = dto.EServiceLeaveDate,
            ETerminationDate = dto.ETerminationDate,
            EStation = dto.EStation,
            ENonPf = dto.ENonPf,
            EShiftStart = dto.EShiftStart,
            EName = dto.EName,
            EPfno = dto.EPfno,
            EBank = dto.EBank,
            EOfSeasonBasic = dto.EOfSeasonBasic,
            ELeaveCategory = dto.ELeaveCategory,
            RollStatus = dto.RollStatus,
            EGratuityLicId = dto.EGratuityLicId,
            ESuperLicId = dto.ESuperLicId,
            EDepartment = dto.EDepartment,
            eSubSectionSeasonal = dto.eSubSectionSeasonal,
            eSubSectionOfSeasonal = dto.eSubSectionOfSeasonal,
            EQuarterNo = dto.EQuarterNo,
            EClubMember = dto.EClubMember,
            ERetainingAdvance = dto.ERetainingAdvance,
            ERetainingInterest = dto.ERetainingInterest,
            ERetainingLoan = dto.ERetainingLoan,
            ERetainingBipfLoan = dto.ERetainingBipfLoan,
            EReasonOfLeaving = dto.EReasonOfLeaving,
            EAbsentDaysOp = dto.EAbsentDaysOp,
            EGuardianName = dto.EGuardianName,
            EGuardianAdd = dto.EGuardianAdd,
            EGuardianRelation = dto.EGuardianRelation,
            EExGratiaAmount = dto.EExGratiaAmount,
            EDoaQuarterI = dto.EDoaQuarterI,
            EDoaQuarterII = dto.EDoaQuarterII,
            EQuarterSize = dto.EQuarterSize,
            EQuarterPlace = dto.EQuarterPlace,
            ERefFormNoGgca = dto.ERefFormNoGgca,
            EShiftStartOffSeason = dto.EShiftStartOffSeason,
            EWeeklyOffOffSeason = dto.EWeeklyOffOffSeason,
            ELeaveCFNotApplicable = dto.ELeaveCFNotApplicable,
            EDistSugarQty = dto.EDistSugarQty,
            EDueLeavePaidUpto = dto.EDueLeavePaidUpto,
            EBonusNotPayable = dto.EBonusNotPayable,
            EImpAcCode = dto.EImpAcCode,
            EMobileNo = dto.EMobileNo,
            EIfscCode = dto.EIfscCode,
            EFhRelation = dto.EFhRelation,
            EPenClosDate = dto.EPenClosDate,
            ELeavingReason = dto.ELeavingReason,
            ECardType = dto.ECardType,
            EFlexibleTimingAllowed = dto.EFlexibleTimingAllowed,
            EEmailAddress = dto.EEmailAddress,
            EPhysical = dto.EPhysical,
            ESuspention = dto.ESuspention,
            EUanNumber = dto.EUanNumber,
            EAadharNo = dto.EAadharNo,
            EFixedPf = dto.EFixedPf,
        };
            var resData = await _repo.AddAsync(entity);
            if (resData != null)
            {
                response = resData;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }

    #endregion

    #region UpdateAsync
    public async Task<CommonResponse> UpdateAsync(string id, HRMS_UpdateEmployeeDto dto)
    {
        var response = new CommonResponse();
        try
        {
           var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
            {
                throw new InvalidOperationException("Employee not found.");
            }
            entity.ECode = id;
            entity.EFirstName = dto.EFirstName;
            entity.EMiddleName = dto.EMiddleName;
            entity.ELastName = dto.ELastName;
            entity.EFather = dto.EFather;
            entity.EMother = dto.EMother;
            entity.EDob = dto.EDob;
            entity.EDoj = dto.EDoj;
            entity.EConDate = dto.EConDate;
            entity.EDor = dto.EDor;
            entity.EPadd = dto.EPadd;
            entity.ECadd = dto.ECadd;
            entity.ESection = dto.ESection;
            entity.EGrade = dto.EGrade;
            entity.EBasic = dto.EBasic;
            entity.ENominee1 = dto.ENominee1;
            entity.ENominee2 = dto.ENominee2;
            entity.ERelationship1 = dto.ERelationship1;
            entity.ERelationship2 = dto.ERelationship2;
            entity.EPanNo = dto.EPanNo;
            entity.EAccount = dto.EAccount;
            entity.ECategory = dto.ECategory;
            entity.EDesig = dto.EDesig;
            entity.EPayMode = dto.EPayMode;
            entity.ENominee1Dob = dto.ENominee1Dob;
            entity.ENominee2Dob = dto.ENominee2Dob;
            entity.EShare1 = dto.EShare1;
            entity.EPensionMember = dto.EPensionMember;
            entity.EFamilyPensionNo = dto.EFamilyPensionNo;
            entity.EPfEmpOp = dto.EPfEmpOp;
            entity.EPfErOp = dto.EPfErOp;
            entity.EPfOpDate = dto.EPfOpDate;
            entity.EPfClosDate = dto.EPfClosDate;
            entity.ESex = dto.ESex;
            entity.EPliNumber = dto.EPliNumber;
            entity.EWeeklyOff = dto.EWeeklyOff;
            entity.EOverTime = dto.EOverTime;
            entity.EOverTimeRate = dto.EOverTimeRate;
            entity.EMarried = dto.EMarried;
            entity.EDom = dto.EDom;
            entity.EPlaceBirth = dto.EPlaceBirth;
            entity.EBloodGroup = dto.EBloodGroup;
            entity.EReligion = dto.EReligion;
            entity.ECaste = dto.ECaste;
            entity.ECardNumber = dto.ECardNumber;
            entity.EPhoto = dto.EPhoto;
            entity.ESeasonal = dto.ESeasonal;
            entity.EReliever = dto.EReliever;
            entity.ESkillType = dto.ESkillType;
            entity.EClass = dto.EClass;
            entity.ELock = dto.ELock;
            entity.EExpDate = dto.EExpDate;
            entity.ERegisterNo = dto.ERegisterNo;
            entity.EGratuityPolicyNo = dto.EGratuityPolicyNo;
            entity.ESaAcCode = dto.ESaAcCode;
            entity.ELoanAcCode = dto.ELoanAcCode;
            entity.EDetailHeadCode = dto.EDetailHeadCode;
            entity.ECcCode = dto.ECcCode;
            entity.ETdsAcCode = dto.ETdsAcCode;
            entity.EServiceLeaveDate = dto.EServiceLeaveDate;
            entity.ETerminationDate = dto.ETerminationDate;
            entity.EStation = dto.EStation;
            entity.ENonPf = dto.ENonPf;
            entity.EShiftStart = dto.EShiftStart;
            entity.EName = dto.EName;
            entity.EPfno = dto.EPfno;
            entity.EBank = dto.EBank;
            entity.EOfSeasonBasic = dto.EOfSeasonBasic;
            entity.ELeaveCategory = dto.ELeaveCategory;
            entity.RollStatus = dto.RollStatus;
            entity.EGratuityLicId = dto.EGratuityLicId;
            entity.ESuperLicId = dto.ESuperLicId;
            entity.EDepartment = dto.EDepartment;
            entity.eSubSectionSeasonal = dto.eSubSectionSeasonal;
            entity.eSubSectionOfSeasonal = dto.eSubSectionOfSeasonal;
            entity.EQuarterNo = dto.EQuarterNo;
            entity.EClubMember = dto.EClubMember;
            entity.ERetainingAdvance = dto.ERetainingAdvance;
            entity.ERetainingInterest = dto.ERetainingInterest;
            entity.ERetainingLoan = dto.ERetainingLoan;
            entity.ERetainingBipfLoan = dto.ERetainingBipfLoan;
            entity.EReasonOfLeaving = dto.EReasonOfLeaving;
            entity.EAbsentDaysOp = dto.EAbsentDaysOp;
            entity.EGuardianName = dto.EGuardianName;
            entity.EGuardianAdd = dto.EGuardianAdd;
            entity.EGuardianRelation = dto.EGuardianRelation;
            entity.EExGratiaAmount = dto.EExGratiaAmount;
            entity.EDoaQuarterI = dto.EDoaQuarterI;
            entity.EDoaQuarterII = dto.EDoaQuarterII;
            entity.EQuarterSize = dto.EQuarterSize;
            entity.EQuarterPlace = dto.EQuarterPlace;
            entity.ERefFormNoGgca = dto.ERefFormNoGgca;
            entity.EShiftStartOffSeason = dto.EShiftStartOffSeason;
            entity.EWeeklyOffOffSeason = dto.EWeeklyOffOffSeason;
            entity.ELeaveCFNotApplicable = dto.ELeaveCFNotApplicable;
            entity.EDistSugarQty = dto.EDistSugarQty;
            entity.EDueLeavePaidUpto = dto.EDueLeavePaidUpto;
            entity.EBonusNotPayable = dto.EBonusNotPayable;
            entity.EImpAcCode = dto.EImpAcCode;
            entity.EMobileNo = dto.EMobileNo;
            entity.EIfscCode = dto.EIfscCode;
            entity.EFhRelation = dto.EFhRelation;
            entity.EPenClosDate = dto.EPenClosDate;
            entity.ELeavingReason = dto.ELeavingReason;
            entity.ECardType = dto.ECardType;
            entity.EFlexibleTimingAllowed = dto.EFlexibleTimingAllowed;
            entity.EEmailAddress = dto.EEmailAddress;
            entity.EPhysical = dto.EPhysical;
            entity.ESuspention = dto.ESuspention;
            entity.EUanNumber = dto.EUanNumber;
            entity.EAadharNo = dto.EAadharNo;
            entity.EFixedPf = dto.EFixedPf;

            var resData = await _repo.UpdateAsync(entity);
            if (resData != null)
            {
                response.Code = resData.Code;
                response.Success = resData.Success;
                response.Message = resData.Message;
            }
        }
        catch (Exception ex)
        {
            response.Code = "999";
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }
    #endregion

    #region DeleteAsync
    public async Task<List<CheckChildRecordsResultDto>> DeleteAsync(string id)
    {
        try
        {
            var resData = await _repo.DeleteAsync(id);
            if (resData != null && resData.Any())
            {
                return resData;
            }
            return new List<CheckChildRecordsResultDto>
         {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = "No response received from repository.",
                CanDelete = false
            }
        };
        }
        catch (Exception ex)
        {
            return new List<CheckChildRecordsResultDto>
        {
            new CheckChildRecordsResultDto
            {
                Code = "999",
                Success = false,
                Message = ex.Message,
                CanDelete = false
            }
        };
        }
    }



    #endregion

    #region MapToDto
    private static HRMS_EmployeeDto MapToDto(Employee e) => new()
    {
        ECode = e.ECode,
        EFirstName = e.EFirstName,
        EMiddleName = e.EMiddleName,
        ELastName = e.ELastName,
        EFather = e.EFather,
        EMother = e.EMother,
        EDob = e.EDob,
        EDoj = e.EDoj,
        EConDate = e.EConDate,
        EDor = e.EDor,
        EPadd = e.EPadd,
        ECadd = e.ECadd,
        ESection = e.ESection,
        EGrade = e.EGrade,
        EBasic = e.EBasic,
        ENominee1 = e.ENominee1,
        ENominee2 = e.ENominee2,
        ERelationship1 = e.ERelationship1,
        ERelationship2 = e.ERelationship2,
        EPanNo = e.EPanNo,
        EAccount = e.EAccount,
        ECategory = e.ECategory,
        EDesig = e.EDesig,
        EPayMode = e.EPayMode,
        ENominee1Dob = e.ENominee1Dob,
        ENominee2Dob = e.ENominee2Dob,
        EShare1 = e.EShare1,
        EPensionMember = e.EPensionMember,
        EFamilyPensionNo = e.EFamilyPensionNo,
        EPfEmpOp = e.EPfEmpOp,
        EPfErOp = e.EPfErOp,
        EPfOpDate = e.EPfOpDate,
        EPfClosDate = e.EPfClosDate,
        ESex = e.ESex,
        EPliNumber = e.EPliNumber,
        EWeeklyOff = e.EWeeklyOff,
        EOverTime = e.EOverTime,
        EOverTimeRate = e.EOverTimeRate,
        EMarried = e.EMarried,
        EDom = e.EDom,
        EPlaceBirth = e.EPlaceBirth,
        EBloodGroup = e.EBloodGroup,
        EReligion = e.EReligion,
        ECaste = e.ECaste,
        ECardNumber = e.ECardNumber,
        EPhoto = e.EPhoto,
        ESeasonal = e.ESeasonal,
        EReliever = e.EReliever,
        ESkillType = e.ESkillType,
        EClass = e.EClass,
        ELock = e.ELock,
        EExpDate = e.EExpDate,
        ERegisterNo = e.ERegisterNo,
        EGratuityPolicyNo = e.EGratuityPolicyNo,
        ESaAcCode = e.ESaAcCode,
        ELoanAcCode = e.ELoanAcCode,
        EDetailHeadCode = e.EDetailHeadCode,
        ECcCode = e.ECcCode,
        ETdsAcCode = e.ETdsAcCode,
        EServiceLeaveDate = e.EServiceLeaveDate,
        ETerminationDate = e.ETerminationDate,
        EStation = e.EStation,
        ENonPf = e.ENonPf,
        EShiftStart = e.EShiftStart,
        EName = e.EName,
        EPfno = e.EPfno,
        EBank = e.EBank,
        EOfSeasonBasic = e.EOfSeasonBasic,
        ELeaveCategory = e.ELeaveCategory,
        RollStatus = e.RollStatus,
        EGratuityLicId = e.EGratuityLicId,
        ESuperLicId = e.ESuperLicId,
        EDepartment = e.EDepartment,
        eSubSectionSeasonal = e.eSubSectionSeasonal,
        eSubSectionOfSeasonal = e.eSubSectionOfSeasonal,
        EQuarterNo = e.EQuarterNo,
        EClubMember = e.EClubMember,
        ERetainingAdvance = e.ERetainingAdvance,
        ERetainingInterest = e.ERetainingInterest,
        ERetainingLoan = e.ERetainingLoan,
        ERetainingBipfLoan = e.ERetainingBipfLoan,
        EReasonOfLeaving = e.EReasonOfLeaving,
        EAbsentDaysOp = e.EAbsentDaysOp,
        EGuardianName = e.EGuardianName,
        EGuardianAdd = e.EGuardianAdd,
        EGuardianRelation = e.EGuardianRelation,
        EExGratiaAmount = e.EExGratiaAmount,
        EDoaQuarterI = e.EDoaQuarterI,
        EDoaQuarterII = e.EDoaQuarterII,
        EQuarterSize = e.EQuarterSize,
        EQuarterPlace = e.EQuarterPlace,
        ERefFormNoGgca = e.ERefFormNoGgca,
        EShiftStartOffSeason = e.EShiftStartOffSeason,
        EWeeklyOffOffSeason = e.EWeeklyOffOffSeason,
        ELeaveCFNotApplicable = e.ELeaveCFNotApplicable,
        EDistSugarQty = e.EDistSugarQty,
        EDueLeavePaidUpto = e.EDueLeavePaidUpto,
        EBonusNotPayable = e.EBonusNotPayable,
        EImpAcCode = e.EImpAcCode,
        EMobileNo = e.EMobileNo,
        EIfscCode = e.EIfscCode,
        EFhRelation = e.EFhRelation,
        EPenClosDate = e.EPenClosDate,
        ELeavingReason = e.ELeavingReason,
        ECardType = e.ECardType,
        EFlexibleTimingAllowed = e.EFlexibleTimingAllowed,
        EEmailAddress = e.EEmailAddress,
        EPhysical = e.EPhysical,
        ESuspention = e.ESuspention,
        EUanNumber = e.EUanNumber,
        EAadharNo = e.EAadharNo,
        EFixedPf = e.EFixedPf,
    };
    #endregion
}