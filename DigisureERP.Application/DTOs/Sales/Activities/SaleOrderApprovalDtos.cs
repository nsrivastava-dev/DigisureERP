namespace DigisureERP.Application.DTOs.Sales.Activities;

public class SaleOrderApprovalListDto
{
    public int DataPeriod { get; set; }
    public string? DataPeriodName { get; set; }
    public int SaleOrderNumber { get; set; }
    public int? PartyCode { get; set; }
    public string? PartyName { get; set; }
    public DateTime? OrderDate { get; set; }
    public DateTime? ValidFromDate { get; set; }
    public DateTime? ValidTillDate { get; set; }
    public string? PartyOrderNumber { get; set; }
    public decimal? TotalQuantity { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? CreatedByName { get; set; }
    public string? CreatedOn { get; set; }
    public bool IsSentForApproval { get; set; }
}

public class SaleOrderApproveDto
{
    public int SaleOrderNumber { get; set; }
    public int DataPeriod { get; set; }         
    public string? ApprovedBy { get; set; }      
    public DateTime? ApprovedDate { get; set; }  
}