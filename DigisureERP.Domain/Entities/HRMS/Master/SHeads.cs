//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class SHeads
{
        public string ShCode { get; set; } = string.Empty;
        public string ShName { get; set; } = string.Empty;
        public byte ShNature { get; set; }
        public bool ShType { get; set; }
        public bool? ShWorkingDays { get; set; }
        public bool? ShDaysEntry { get; set; }
        public string? ShAcCode { get; set; }
        public string? ShDcCode { get; set; }
        public short? ShCcCode { get; set; }
        public bool? ShEmpWise { get; set; }
        public string ShShortName { get; set; } = string.Empty;
        public decimal? ShMultiFactor { get; set; }
        public bool? ShConsiderForIncometax { get; set; }
        public bool? ShConsiderForIncomtax { get; set; }
        public bool? ShDeductionFromEarning { get; set; }
        public bool? ShExcludeLeave { get; set; }
        public string? ShApplicableDept { get; set; }
        public bool? ShConsiderForOverTime { get; set; }
        public byte? ShHeadType { get; set; }
        public byte? ShPrintOrder { get; set; }
        public bool? ShBasedOn { get; set; }
}