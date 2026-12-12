//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_EmployeeExportRow
public class HRMS_EmployeeExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Employee Code")]
    [ExportColumn(1)]
    public string? EmployeeCode { get; set; }

    //======= Row Number 2 ===========
    [Display(Name = "First Name")]
    [ExportColumn(2)]
    public string? FirstName { get; set; }

    //======= Row Number 3 ===========
    [Display(Name = "Middle Name")]
    [ExportColumn(3)]
    public string? MiddleName { get; set; }

    //======= Row Number 4 ===========
    [Display(Name = "Last Name")]
    [ExportColumn(4)]
    public string? LastName { get; set; }

    //======= Row Number 5 ===========
    [Display(Name = "Father Name")]
    [ExportColumn(5)]
    public string? FatherName { get; set; }

    //======= Row Number 6 ===========
    [Display(Name = "Mother Name")]
    [ExportColumn(6)]
    public string? MotherName { get; set; }

    //======= Row Number 7 ===========
    [Display(Name = "Date Of Birth")]
    [ExportColumn(7)]
    public string? DateOfBirth { get; set; }

    //======= Row Number 8 ===========
    [Display(Name = "Date Of Joining")]
    [ExportColumn(8)]
    public string? DateOfJoining { get; set; }

    //======= Row Number 9 ===========
    [Display(Name = "E_ CON_ DATE")]
    [ExportColumn(9)]
    public string? E_CON_DATE { get; set; }

    //======= Row Number 10 ===========
    [Display(Name = "Date Of Resignation")]
    [ExportColumn(10)]
    public string? DateOfResignation { get; set; }

    //======= Row Number 11 ===========
    [Display(Name = "PADD")]
    [ExportColumn(11)]
    public string? PADD { get; set; }

    //======= Row Number 12 ===========
    [Display(Name = "CADD")]
    [ExportColumn(12)]
    public string? CADD { get; set; }

    //======= Row Number 13 ===========
    [Display(Name = "Section")]
    [ExportColumn(13)]
    public string? Section { get; set; }

    //======= Row Number 14 ===========
    [Display(Name = "Grade")]
    [ExportColumn(14)]
    public string? Grade { get; set; }

    //======= Row Number 15 ===========
    [Display(Name = "Basic")]
    [ExportColumn(15)]
    public string? Basic { get; set; }

    //======= Row Number 16 ===========
    [Display(Name = "Nominee 1")]
    [ExportColumn(16)]
    public string? Nominee1 { get; set; }

    //======= Row Number 17 ===========
    [Display(Name = "Nominee 2")]
    [ExportColumn(17)]
    public string? Nominee2 { get; set; }

    //======= Row Number 18 ===========
    [Display(Name = "Relationship 1")]
    [ExportColumn(18)]
    public string? Relationship1 { get; set; }

    //======= Row Number 19 ===========
    [Display(Name = "Relationship 2")]
    [ExportColumn(19)]
    public string? Relationship2 { get; set; }

    //======= Row Number 20 ===========
    [Display(Name = "PAN Number")]
    [ExportColumn(20)]
    public string? PANNumber { get; set; }

    //======= Row Number 21 ===========
    [Display(Name = "Account")]
    [ExportColumn(21)]
    public string? Account { get; set; }

    //======= Row Number 22 ===========
    [Display(Name = "Category")]
    [ExportColumn(22)]
    public string? Category { get; set; }

    //======= Row Number 23 ===========
    [Display(Name = "Designation")]
    [ExportColumn(23)]
    public string? Designation { get; set; }

    //======= Row Number 24 ===========
    [Display(Name = "Pay Mode")]
    [ExportColumn(24)]
    public string? PayMode { get; set; }

    //======= Row Number 25 ===========
    [Display(Name = "Nominee DOB 1")]
    [ExportColumn(25)]
    public string? NomineeDOB1 { get; set; }

    //======= Row Number 26 ===========
    [Display(Name = "Nominee DOB 2")]
    [ExportColumn(26)]
    public string? NomineeDOB2 { get; set; }

    //======= Row Number 27 ===========
    [Display(Name = "Share")]
    [ExportColumn(27)]
    public string? Share { get; set; }

    //======= Row Number 28 ===========
    [Display(Name = "Is Pension Member")]
    [ExportColumn(28)]
    public string? IsPensionMember { get; set; }

    //======= Row Number 29 ===========
    [Display(Name = "Family Pension Number")]
    [ExportColumn(29)]
    public string? FamilyPensionNumber { get; set; }

    //======= Row Number 30 ===========
    [Display(Name = "PF Employee Openning")]
    [ExportColumn(30)]
    public string? PFEmployeeOpenning { get; set; }

    //======= Row Number 31 ===========
    [Display(Name = "PF ER OP")]
    [ExportColumn(31)]
    public string? PFEROP { get; set; }

    //======= Row Number 32 ===========
    [Display(Name = "PF Opening Date")]
    [ExportColumn(32)]
    public string? PFOpeningDate { get; set; }

    //======= Row Number 33 ===========
    [Display(Name = "PF Close Date")]
    [ExportColumn(33)]
    public string? PFCloseDate { get; set; }

    //======= Row Number 34 ===========
    [Display(Name = "Sex")]
    [ExportColumn(34)]
    public string? Sex { get; set; }

    //======= Row Number 35 ===========
    [Display(Name = "PLI Number")]
    [ExportColumn(35)]
    public string? PLINumber { get; set; }

    //======= Row Number 36 ===========
    [Display(Name = "Is Weekly Off")]
    [ExportColumn(36)]
    public string? IsWeeklyOff { get; set; }

    //======= Row Number 37 ===========
    [Display(Name = "Is Overtime")]
    [ExportColumn(37)]
    public string? IsOvertime { get; set; }

    //======= Row Number 38 ===========
    [Display(Name = "Overtime Rate")]
    [ExportColumn(38)]
    public string? OvertimeRate { get; set; }

    //======= Row Number 39 ===========
    [Display(Name = "Is Married")]
    [ExportColumn(39)]
    public string? IsMarried { get; set; }

    //======= Row Number 40 ===========
    [Display(Name = "Date Of Marriage")]
    [ExportColumn(40)]
    public string? DateOfMarriage { get; set; }

    //======= Row Number 41 ===========
    [Display(Name = "Birth Place")]
    [ExportColumn(41)]
    public string? BirthPlace { get; set; }

    //======= Row Number 42 ===========
    [Display(Name = "Blodd Group")]
    [ExportColumn(42)]
    public string? BloddGroup { get; set; }

    //======= Row Number 43 ===========
    [Display(Name = "Religion")]
    [ExportColumn(43)]
    public string? Religion { get; set; }

    //======= Row Number 44 ===========
    [Display(Name = "Caste")]
    [ExportColumn(44)]
    public string? Caste { get; set; }

    //======= Row Number 45 ===========
    [Display(Name = "Card Number")]
    [ExportColumn(45)]
    public string? CardNumber { get; set; }

    //======= Row Number 46 ===========
    [Display(Name = "Photo")]
    [ExportColumn(46)]
    public string? Photo { get; set; }

    //======= Row Number 47 ===========
    [Display(Name = "Is Seasonal")]
    [ExportColumn(47)]
    public string? IsSeasonal { get; set; }

    //======= Row Number 48 ===========
    [Display(Name = "Reliever")]
    [ExportColumn(48)]
    public string? Reliever { get; set; }

    //======= Row Number 49 ===========
    [Display(Name = "Skill Type")]
    [ExportColumn(49)]
    public string? SkillType { get; set; }

    //======= Row Number 50 ===========
    [Display(Name = "Class Name")]
    [ExportColumn(50)]
    public string? ClassName { get; set; }

    //======= Row Number 51 ===========
    [Display(Name = "Is Lock")]
    [ExportColumn(51)]
    public string? IsLock { get; set; }

    //======= Row Number 52 ===========
    [Display(Name = "Date Of Expiry")]
    [ExportColumn(52)]
    public string? DateOfExpiry { get; set; }

    //======= Row Number 53 ===========
    [Display(Name = "Register Number")]
    [ExportColumn(53)]
    public string? RegisterNumber { get; set; }

    //======= Row Number 54 ===========
    [Display(Name = "Gratuity Policy Number")]
    [ExportColumn(54)]
    public string? GratuityPolicyNumber { get; set; }

    //======= Row Number 55 ===========
    [Display(Name = "SA Account Code")]
    [ExportColumn(55)]
    public string? SAAccountCode { get; set; }

    //======= Row Number 56 ===========
    [Display(Name = "Loan Account Code")]
    [ExportColumn(56)]
    public string? LoanAccountCode { get; set; }

    //======= Row Number 57 ===========
    [Display(Name = "Detail Head Code")]
    [ExportColumn(57)]
    public string? DetailHeadCode { get; set; }

    //======= Row Number 58 ===========
    [Display(Name = "CC CODE")]
    [ExportColumn(58)]
    public string? CCCODE { get; set; }

    //======= Row Number 59 ===========
    [Display(Name = "TDS Account Code")]
    [ExportColumn(59)]
    public string? TDSAccountCode { get; set; }

    //======= Row Number 60 ===========
    [Display(Name = "Date Of Service Leave")]
    [ExportColumn(60)]
    public string? DateOfServiceLeave { get; set; }

    //======= Row Number 61 ===========
    [Display(Name = "Date Of Termination")]
    [ExportColumn(61)]
    public string? DateOfTermination { get; set; }

    //======= Row Number 62 ===========
    [Display(Name = "Station Name")]
    [ExportColumn(62)]
    public string? StationName { get; set; }

    //======= Row Number 63 ===========
    [Display(Name = "Is NON PF")]
    [ExportColumn(63)]
    public string? IsNONPF { get; set; }

    //======= Row Number 64 ===========
    [Display(Name = "Shift Start")]
    [ExportColumn(64)]
    public string? ShiftStart { get; set; }

    //======= Row Number 65 ===========
    [Display(Name = "Employee Name")]
    [ExportColumn(65)]
    public string? EmployeeName { get; set; }

    //======= Row Number 66 ===========
    [Display(Name = "PF Number")]
    [ExportColumn(66)]
    public string? PFNumber { get; set; }

    //======= Row Number 67 ===========
    [Display(Name = "Bank Name")]
    [ExportColumn(67)]
    public string? BankName { get; set; }

    //======= Row Number 68 ===========
    [Display(Name = "OF Season Basic")]
    [ExportColumn(68)]
    public string? OFSeasonBasic { get; set; }

    //======= Row Number 69 ===========
    [Display(Name = "Leave Category")]
    [ExportColumn(69)]
    public string? LeaveCategory { get; set; }

    //======= Row Number 70 ===========
    [Display(Name = "Roll Status")]
    [ExportColumn(70)]
    public string? RollStatus { get; set; }

    //======= Row Number 71 ===========
    [Display(Name = "Gratuity LIC ID")]
    [ExportColumn(71)]
    public string? GratuityLICID { get; set; }

    //======= Row Number 72 ===========
    [Display(Name = "Super LIC ID")]
    [ExportColumn(72)]
    public string? SuperLICID { get; set; }

    //======= Row Number 73 ===========
    [Display(Name = "Department Name")]
    [ExportColumn(73)]
    public string? DepartmentName { get; set; }

    //======= Row Number 74 ===========
    [Display(Name = "Sub Section Seasonal")]
    [ExportColumn(74)]
    public string? eSubSectionSeasonal { get; set; }

    //======= Row Number 75 ===========
    [Display(Name = "Sub Section Of Seasonal")]
    [ExportColumn(75)]
    public string? eSubSectionOfSeasonal { get; set; }

    //======= Row Number 76 ===========
    [Display(Name = "Quarter Number")]
    [ExportColumn(76)]
    public string? QuarterNumber { get; set; }

    //======= Row Number 77 ===========
    [Display(Name = "Is Club Member")]
    [ExportColumn(77)]
    public string? IsClubMember { get; set; }

    //======= Row Number 78 ===========
    [Display(Name = "Retaining Advance")]
    [ExportColumn(78)]
    public string? RetainingAdvance { get; set; }

    //======= Row Number 79 ===========
    [Display(Name = "Retaining Interest")]
    [ExportColumn(79)]
    public string? RetainingInterest { get; set; }

    //======= Row Number 80 ===========
    [Display(Name = "Retaining Loan")]
    [ExportColumn(80)]
    public string? RetainingLoan { get; set; }

    //======= Row Number 81 ===========
    [Display(Name = "Retaining BIPF Loan")]
    [ExportColumn(81)]
    public string? RetainingBIPFLoan { get; set; }

    //======= Row Number 82 ===========
    [Display(Name = "Reason Of Leaving")]
    [ExportColumn(82)]
    public string? ReasonOfLeaving { get; set; }

    //======= Row Number 83 ===========
    [Display(Name = "Absent Days OP")]
    [ExportColumn(83)]
    public string? AbsentDaysOP { get; set; }

    //======= Row Number 84 ===========
    [Display(Name = "Guardian Name")]
    [ExportColumn(84)]
    public string? GuardianName { get; set; }

    //======= Row Number 85 ===========
    [Display(Name = "Guardian Address")]
    [ExportColumn(85)]
    public string? GuardianAddress { get; set; }

    //======= Row Number 86 ===========
    [Display(Name = "Guardian Relation")]
    [ExportColumn(86)]
    public string? GuardianRelation { get; set; }

    //======= Row Number 87 ===========
    [Display(Name = "Ex Gratia Amount")]
    [ExportColumn(87)]
    public string? ExGratiaAmount { get; set; }

    //======= Row Number 88 ===========
    [Display(Name = "DOA Quarter I")]
    [ExportColumn(88)]
    public string? DOAQuarterI { get; set; }

    //======= Row Number 89 ===========
    [Display(Name = "DOA Quarter II")]
    [ExportColumn(89)]
    public string? DOAQuarterII { get; set; }

    //======= Row Number 90 ===========
    [Display(Name = "Quarter Size")]
    [ExportColumn(90)]
    public string? QuarterSize { get; set; }

    //======= Row Number 91 ===========
    [Display(Name = "Quarter Place")]
    [ExportColumn(91)]
    public string? QuarterPlace { get; set; }

    //======= Row Number 92 ===========
    [Display(Name = "Ref Form No GGCA")]
    [ExportColumn(92)]
    public string? RefFormNoGGCA { get; set; }

    //======= Row Number 93 ===========
    [Display(Name = "Shift Start Off Season")]
    [ExportColumn(93)]
    public string? ShiftStartOffSeason { get; set; }

    //======= Row Number 94 ===========
    [Display(Name = "Weekly Off Season")]
    [ExportColumn(94)]
    public string? WeeklyOffSeason { get; set; }

    //======= Row Number 95 ===========
    [Display(Name = "Leave CF Not Applicable")]
    [ExportColumn(95)]
    public string? LeaveCFNotApplicable { get; set; }

    //======= Row Number 96 ===========
    [Display(Name = "Dist. Sugar Qty.")]
    [ExportColumn(96)]
    public string? DistSugarQty { get; set; }

    //======= Row Number 97 ===========
    [Display(Name = "Due Leave Paid Upto")]
    [ExportColumn(97)]
    public string? DueLeavePaidUpto { get; set; }

    //======= Row Number 98 ===========
    [Display(Name = "Bonus Not Payable")]
    [ExportColumn(98)]
    public string? BonusNotPayable { get; set; }

    //======= Row Number 99 ===========
    [Display(Name = "IMP Account Code")]
    [ExportColumn(99)]
    public string? IMPAccountCode { get; set; }

    //======= Row Number 100 ===========
    [Display(Name = "Mobile Number")]
    [ExportColumn(100)]
    public string? MobileNumber { get; set; }

    //======= Row Number 101 ===========
    [Display(Name = "IFSC Code")]
    [ExportColumn(101)]
    public string? IFSCCode { get; set; }

    //======= Row Number 102 ===========
    [Display(Name = "FH Relation")]
    [ExportColumn(102)]
    public string? FHRelation { get; set; }

    //======= Row Number 103 ===========
    [Display(Name = "PEN Close Date")]
    [ExportColumn(103)]
    public string? PENCloseDate { get; set; }

    //======= Row Number 104 ===========
    [Display(Name = "Leaving Reason")]
    [ExportColumn(104)]
    public string? LeavingReason { get; set; }

    //======= Row Number 105 ===========
    [Display(Name = "Card Type")]
    [ExportColumn(105)]
    public string? CardType { get; set; }

    //======= Row Number 106 ===========
    [Display(Name = "Is Flexible Timing Allowed")]
    [ExportColumn(106)]
    public string? IsFlexibleTimingAllowed { get; set; }

    //======= Row Number 107 ===========
    [Display(Name = "Email Address")]
    [ExportColumn(107)]
    public string? EmailAddress { get; set; }

    //======= Row Number 108 ===========
    [Display(Name = "Is Physical")]
    [ExportColumn(108)]
    public string? IsPhysical { get; set; }

    //======= Row Number 109 ===========
    [Display(Name = "Is Suspention")]
    [ExportColumn(109)]
    public string? IsSuspention { get; set; }

    //======= Row Number 110 ===========
    [Display(Name = "UAN Number")]
    [ExportColumn(110)]
    public string? UANNumber { get; set; }

    //======= Row Number 111 ===========
    [Display(Name = "Aadhar Number")]
    [ExportColumn(111)]
    public string? AadharNumber { get; set; }

    //======= Row Number 112 ===========
    [Display(Name = "Fixed PF")]
    [ExportColumn(112)]
    public string? FixedPF { get; set; }
}
#endregion

#region HRMS_EmployeeLookupDto
public class HRMS_EmployeeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_EmployeeDto        
public class HRMS_EmployeeDto
{
    public string ECode { get; set; } = string.Empty;
    public string? EFirstName { get; set; }
    public string? EMiddleName { get; set; }
    public string? ELastName { get; set; }
    public string? EFather { get; set; }
    public string? EMother { get; set; }
    public DateTime? EDob { get; set; }
    public DateTime? EDoj { get; set; }
    public DateTime? EConDate { get; set; }
    public DateTime? EDor { get; set; }
    public string? EPadd { get; set; }
    public string? ECadd { get; set; }
    public string? ESection { get; set; }
    public string? EGrade { get; set; }
    public decimal? EBasic { get; set; }
    public string? ENominee1 { get; set; }
    public string? ENominee2 { get; set; }
    public string? ERelationship1 { get; set; }
    public string? ERelationship2 { get; set; }
    public string? EPanNo { get; set; }
    public string? EAccount { get; set; }
    public string? ECategory { get; set; }
    public string? EDesig { get; set; }
    public byte? EPayMode { get; set; }
    public DateTime? ENominee1Dob { get; set; }
    public DateTime? ENominee2Dob { get; set; }
    public int? EShare1 { get; set; }
    //public int? EShare2 { get; set; }
    public bool? EPensionMember { get; set; }
    public int? EFamilyPensionNo { get; set; }
    public decimal? EPfEmpOp { get; set; }
    public decimal? EPfErOp { get; set; }
    public DateTime? EPfOpDate { get; set; }
    public DateTime? EPfClosDate { get; set; }
    public bool? ESex { get; set; }
    public string? EPliNumber { get; set; }
    public byte? EWeeklyOff { get; set; }
    public bool? EOverTime { get; set; }
    public decimal? EOverTimeRate { get; set; }
    public byte? EMarried { get; set; }
    public DateTime? EDom { get; set; }
    public string? EPlaceBirth { get; set; }
    public string? EBloodGroup { get; set; }
    public string? EReligion { get; set; }
    public string? ECaste { get; set; }
    public int? ECardNumber { get; set; }
    public byte[]? EPhoto { get; set; }
    public bool? ESeasonal { get; set; }
    public byte? EReliever { get; set; }
    public byte? ESkillType { get; set; }
    public string? EClass { get; set; }
    public bool? ELock { get; set; }
    public DateTime? EExpDate { get; set; }
    public string? ERegisterNo { get; set; }
    public string? EGratuityPolicyNo { get; set; }
    public string? ESaAcCode { get; set; }
    public string? ELoanAcCode { get; set; }
    public string? EDetailHeadCode { get; set; }
    public short? ECcCode { get; set; }
    public string? ETdsAcCode { get; set; }
    public DateTime? EServiceLeaveDate { get; set; }
    public DateTime? ETerminationDate { get; set; }
    public string? EStation { get; set; }
    public bool? ENonPf { get; set; }
    public string? EShiftStart { get; set; }
    public string? EName { get; set; }
    public string? EPfno { get; set; }
    public string? EBank { get; set; }
    public decimal? EOfSeasonBasic { get; set; }
    public string? ELeaveCategory { get; set; }
    public int? RollStatus { get; set; }
    public string? EGratuityLicId { get; set; }
    public string? ESuperLicId { get; set; }
    public string? EDepartment { get; set; }
    public string? eSubSectionSeasonal { get; set; }
    public string? eSubSectionOfSeasonal { get; set; }
    public string? EQuarterNo { get; set; }
    public bool? EClubMember { get; set; }
    public string? ERetainingAdvance { get; set; }
    public string? ERetainingInterest { get; set; }
    public decimal? ERetainingLoan { get; set; }
    public decimal? ERetainingBipfLoan { get; set; }
    public string? EReasonOfLeaving { get; set; }
    public decimal? EAbsentDaysOp { get; set; }
    public string? EGuardianName { get; set; }
    public string? EGuardianAdd { get; set; }
    public string? EGuardianRelation { get; set; }
    public decimal? EExGratiaAmount { get; set; }
    public DateTime? EDoaQuarterI { get; set; }
    public DateTime? EDoaQuarterII { get; set; }
    public decimal? EQuarterSize { get; set; }
    public string? EQuarterPlace { get; set; }
    public string? ERefFormNoGgca { get; set; }
    public string? EShiftStartOffSeason { get; set; }
    public byte? EWeeklyOffOffSeason { get; set; }
    public bool? ELeaveCFNotApplicable { get; set; }
    public decimal? EDistSugarQty { get; set; }
    public DateTime? EDueLeavePaidUpto { get; set; }
    public bool? EBonusNotPayable { get; set; }
    public string? EImpAcCode { get; set; }
    public string? EMobileNo { get; set; }
    public string? EIfscCode { get; set; }
    public string? EFhRelation { get; set; }
    public DateTime? EPenClosDate { get; set; }
    public string? ELeavingReason { get; set; }
    public byte? ECardType { get; set; }
    public bool? EFlexibleTimingAllowed { get; set; }
    public string? EEmailAddress { get; set; }
    public bool? EPhysical { get; set; }
    public bool? ESuspention { get; set; }
    public string? EUanNumber { get; set; }
    public string? EAadharNo { get; set; }
    public bool? EFixedPf { get; set; }
}
#endregion

#region HRMS_CreateEmployeeDto
public class HRMS_CreateEmployeeDto
{
    public string ECode { get; set; } = string.Empty;
    public string? EFirstName { get; set; }
    public string? EMiddleName { get; set; }
    public string? ELastName { get; set; }
    public string? EFather { get; set; }
    public string? EMother { get; set; }
    public DateTime? EDob { get; set; }
    public DateTime? EDoj { get; set; }
    public DateTime? EConDate { get; set; }
    public DateTime? EDor { get; set; }
    public string? EPadd { get; set; }
    public string? ECadd { get; set; }
    public string? ESection { get; set; }
    public string? EGrade { get; set; }
    public decimal? EBasic { get; set; }
    public string? ENominee1 { get; set; }
    public string? ENominee2 { get; set; }
    public string? ERelationship1 { get; set; }
    public string? ERelationship2 { get; set; }
    public string? EPanNo { get; set; }
    public string? EAccount { get; set; }
    public string? ECategory { get; set; }
    public string? EDesig { get; set; }
    public byte? EPayMode { get; set; }
    public DateTime? ENominee1Dob { get; set; }
    public DateTime? ENominee2Dob { get; set; }
    public int? EShare1 { get; set; }
    //public int? EShare2 { get; set; }
    public bool? EPensionMember { get; set; }
    public int? EFamilyPensionNo { get; set; }
    public decimal? EPfEmpOp { get; set; }
    public decimal? EPfErOp { get; set; }
    public DateTime? EPfOpDate { get; set; }
    public DateTime? EPfClosDate { get; set; }
    public bool? ESex { get; set; }
    public string? EPliNumber { get; set; }
    public byte? EWeeklyOff { get; set; }
    public bool? EOverTime { get; set; }
    public decimal? EOverTimeRate { get; set; }
    public byte? EMarried { get; set; }
    public DateTime? EDom { get; set; }
    public string? EPlaceBirth { get; set; }
    public string? EBloodGroup { get; set; }
    public string? EReligion { get; set; }
    public string? ECaste { get; set; }
    public int? ECardNumber { get; set; }
    public byte[]? EPhoto { get; set; }
    public bool? ESeasonal { get; set; }
    public byte? EReliever { get; set; }
    public byte? ESkillType { get; set; }
    public string? EClass { get; set; }
    public bool? ELock { get; set; }
    public DateTime? EExpDate { get; set; }
    public string? ERegisterNo { get; set; }
    public string? EGratuityPolicyNo { get; set; }
    public string? ESaAcCode { get; set; }
    public string? ELoanAcCode { get; set; }
    public string? EDetailHeadCode { get; set; }
    public short? ECcCode { get; set; }
    public string? ETdsAcCode { get; set; }
    public DateTime? EServiceLeaveDate { get; set; }
    public DateTime? ETerminationDate { get; set; }
    public string? EStation { get; set; }
    public bool? ENonPf { get; set; }
    public string? EShiftStart { get; set; }
    public string? EName { get; set; }
    public string? EPfno { get; set; }
    public string? EBank { get; set; }
    public decimal? EOfSeasonBasic { get; set; }
    public string? ELeaveCategory { get; set; }
    public int? RollStatus { get; set; }
    public string? EGratuityLicId { get; set; }
    public string? ESuperLicId { get; set; }
    public string? EDepartment { get; set; }
    public string? eSubSectionSeasonal { get; set; }
    public string? eSubSectionOfSeasonal { get; set; }
    public string? EQuarterNo { get; set; }
    public bool? EClubMember { get; set; }
    public string? ERetainingAdvance { get; set; }
    public string? ERetainingInterest { get; set; }
    public decimal? ERetainingLoan { get; set; }
    public decimal? ERetainingBipfLoan { get; set; }
    public string? EReasonOfLeaving { get; set; }
    public decimal? EAbsentDaysOp { get; set; }
    public string? EGuardianName { get; set; }
    public string? EGuardianAdd { get; set; }
    public string? EGuardianRelation { get; set; }
    public decimal? EExGratiaAmount { get; set; }
    public DateTime? EDoaQuarterI { get; set; }
    public DateTime? EDoaQuarterII { get; set; }
    public decimal? EQuarterSize { get; set; }
    public string? EQuarterPlace { get; set; }
    public string? ERefFormNoGgca { get; set; }
    public string? EShiftStartOffSeason { get; set; }
    public byte? EWeeklyOffOffSeason { get; set; }
    public bool? ELeaveCFNotApplicable { get; set; }
    public decimal? EDistSugarQty { get; set; }
    public DateTime? EDueLeavePaidUpto { get; set; }
    public bool? EBonusNotPayable { get; set; }
    public string? EImpAcCode { get; set; }
    public string? EMobileNo { get; set; }
    public string? EIfscCode { get; set; }
    public string? EFhRelation { get; set; }
    public DateTime? EPenClosDate { get; set; }
    public string? ELeavingReason { get; set; }
    public byte? ECardType { get; set; }
    public bool? EFlexibleTimingAllowed { get; set; }
    public string? EEmailAddress { get; set; }
    public bool? EPhysical { get; set; }
    public bool? ESuspention { get; set; }
    public string? EUanNumber { get; set; }
    public string? EAadharNo { get; set; }
    public bool? EFixedPf { get; set; }
}
#endregion

#region HRMS_UpdateEmployeeDto
public class HRMS_UpdateEmployeeDto
{
    public string ECode { get; set; } = string.Empty;
    public string? EFirstName { get; set; }
    public string? EMiddleName { get; set; }
    public string? ELastName { get; set; }
    public string? EFather { get; set; }
    public string? EMother { get; set; }
    public DateTime? EDob { get; set; }
    public DateTime? EDoj { get; set; }
    public DateTime? EConDate { get; set; }
    public DateTime? EDor { get; set; }
    public string? EPadd { get; set; }
    public string? ECadd { get; set; }
    public string? ESection { get; set; }
    public string? EGrade { get; set; }
    public decimal? EBasic { get; set; }
    public string? ENominee1 { get; set; }
    public string? ENominee2 { get; set; }
    public string? ERelationship1 { get; set; }
    public string? ERelationship2 { get; set; }
    public string? EPanNo { get; set; }
    public string? EAccount { get; set; }
    public string? ECategory { get; set; }
    public string? EDesig { get; set; }
    public byte? EPayMode { get; set; }
    public DateTime? ENominee1Dob { get; set; }
    public DateTime? ENominee2Dob { get; set; }
    public int? EShare1 { get; set; }
    //public int? EShare2 { get; set; }
    public bool? EPensionMember { get; set; }
    public int? EFamilyPensionNo { get; set; }
    public decimal? EPfEmpOp { get; set; }
    public decimal? EPfErOp { get; set; }
    public DateTime? EPfOpDate { get; set; }
    public DateTime? EPfClosDate { get; set; }
    public bool? ESex { get; set; }
    public string? EPliNumber { get; set; }
    public byte? EWeeklyOff { get; set; }
    public bool? EOverTime { get; set; }
    public decimal? EOverTimeRate { get; set; }
    public byte? EMarried { get; set; }
    public DateTime? EDom { get; set; }
    public string? EPlaceBirth { get; set; }
    public string? EBloodGroup { get; set; }
    public string? EReligion { get; set; }
    public string? ECaste { get; set; }
    public int? ECardNumber { get; set; }
    public byte[]? EPhoto { get; set; }
    public bool? ESeasonal { get; set; }
    public byte? EReliever { get; set; }
    public byte? ESkillType { get; set; }
    public string? EClass { get; set; }
    public bool? ELock { get; set; }
    public DateTime? EExpDate { get; set; }
    public string? ERegisterNo { get; set; }
    public string? EGratuityPolicyNo { get; set; }
    public string? ESaAcCode { get; set; }
    public string? ELoanAcCode { get; set; }
    public string? EDetailHeadCode { get; set; }
    public short? ECcCode { get; set; }
    public string? ETdsAcCode { get; set; }
    public DateTime? EServiceLeaveDate { get; set; }
    public DateTime? ETerminationDate { get; set; }
    public string? EStation { get; set; }
    public bool? ENonPf { get; set; }
    public string? EShiftStart { get; set; }
    public string? EName { get; set; }
    public string? EPfno { get; set; }
    public string? EBank { get; set; }
    public decimal? EOfSeasonBasic { get; set; }
    public string? ELeaveCategory { get; set; }
    public int? RollStatus { get; set; }
    public string? EGratuityLicId { get; set; }
    public string? ESuperLicId { get; set; }
    public string? EDepartment { get; set; }
    public string? eSubSectionSeasonal { get; set; }
    public string? eSubSectionOfSeasonal { get; set; }
    public string? EQuarterNo { get; set; }
    public bool? EClubMember { get; set; }
    public string? ERetainingAdvance { get; set; }
    public string? ERetainingInterest { get; set; }
    public decimal? ERetainingLoan { get; set; }
    public decimal? ERetainingBipfLoan { get; set; }
    public string? EReasonOfLeaving { get; set; }
    public decimal? EAbsentDaysOp { get; set; }
    public string? EGuardianName { get; set; }
    public string? EGuardianAdd { get; set; }
    public string? EGuardianRelation { get; set; }
    public decimal? EExGratiaAmount { get; set; }
    public DateTime? EDoaQuarterI { get; set; }
    public DateTime? EDoaQuarterII { get; set; }
    public decimal? EQuarterSize { get; set; }
    public string? EQuarterPlace { get; set; }
    public string? ERefFormNoGgca { get; set; }
    public string? EShiftStartOffSeason { get; set; }
    public byte? EWeeklyOffOffSeason { get; set; }
    public bool? ELeaveCFNotApplicable { get; set; }
    public decimal? EDistSugarQty { get; set; }
    public DateTime? EDueLeavePaidUpto { get; set; }
    public bool? EBonusNotPayable { get; set; }
    public string? EImpAcCode { get; set; }
    public string? EMobileNo { get; set; }
    public string? EIfscCode { get; set; }
    public string? EFhRelation { get; set; }
    public DateTime? EPenClosDate { get; set; }
    public string? ELeavingReason { get; set; }
    public byte? ECardType { get; set; }
    public bool? EFlexibleTimingAllowed { get; set; }
    public string? EEmailAddress { get; set; }
    public bool? EPhysical { get; set; }
    public bool? ESuspention { get; set; }
    public string? EUanNumber { get; set; }
    public string? EAadharNo { get; set; }
    public bool? EFixedPf { get; set; }
}
#endregion