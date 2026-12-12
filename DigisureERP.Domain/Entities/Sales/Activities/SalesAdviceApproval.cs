namespace DigisureERP.Domain.Entities.Sales.Activities;

public class SaleAdviceApproval
{
    public int SaleAdviceNumber { get; set; }
    public short DataPeriod { get; set; }
    public int? AgentCode { get; set; }
    public DateTime ValidFromDate { get; set; }
    public DateTime ValidTillDate { get; set; }
    public string? ReferenceNumber { get; set; }
    public decimal? TotalQuantity { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
}