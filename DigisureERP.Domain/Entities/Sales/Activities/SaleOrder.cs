namespace DigisureERP.Domain.Entities.Sales.Activities;

//== Entities : SaleOrder (header) + SaleOrderDetail ==
public class SaleOrder
{
    public int SaleOrderNumber { get; set; }
    public int DataPeriod { get; set; }              
    public string? DataPeriodName { get; set; }
    public int? PartyCode { get; set; }
    public string? PartyName { get; set; }
    public DateTime? OrderDate { get; set; }
    public DateTime ValidFromDate { get; set; }
    public DateTime ValidTillDate { get; set; }
    public string? PartyOrderNumber { get; set; }
    public string? Remarks { get; set; }
    public decimal? TotalQuantity { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; }

    public List<SaleOrderDetail> Details { get; set; } = new();
}


