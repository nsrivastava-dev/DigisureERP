//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class PrintSalaryHeads
{
        public byte PsCode { get; set; }
        public string PsName { get; set; } = string.Empty;
        public string? PsShortName { get; set; }
        public string? PsAddHeads { get; set; }
        public string? PsSubtractHeads { get; set; }
        public byte? PsPrintOrder { get; set; }
        public bool? PsPrintStdValue { get; set; }
        public bool? PsPrintDaysValue { get; set; }
        public byte? PsLineNumber { get; set; }
        public bool? PsPrintBlank { get; set; }
}