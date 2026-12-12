//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Bank_HRMS
{
    public short BCode { get; set; }
    public string BName { get; set; } = string.Empty;
    public string? BAddressLine1 { get; set; }
    public string? BAddressLine2 { get; set; }
    public string? BAccountNo { get; set; }
    public string? BBranchCode { get; set; }
    public string? BRefCode { get; set; }
    public string? BDescription { get; set; }
    public string? BPayIdentifier { get; set; }
    public string? BDebitAcNo { get; set; }
}