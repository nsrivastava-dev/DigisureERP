namespace DigisureERP.Application.DTOs.Sales.Activities;

//== DTOs : SaleOrder ==
public class SaleOrderListDto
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
}

public class SaleOrderDetailDto
{
    public int SerialNumber { get; set; }
    public int ProductCode { get; set; }
    public int ProductGradeCode { get; set; }
    public decimal Quantity { get; set; }
    public decimal? Rate { get; set; }
    public string? Season { get; set; }
}

public class SaleOrderDto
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
    public List<SaleOrderDetailDto> Details { get; set; } = new();
}

public class SaleOrderCreateDto
{
    public int SaleOrderNumber { get; set; }
    public int DataPeriod { get; set; }           
    public int? PartyCode { get; set; }
    public DateTime? OrderDate { get; set; }
    public DateTime ValidFromDate { get; set; }
    public DateTime ValidTillDate { get; set; }
    public string? PartyOrderNumber { get; set; }
    public string? Remarks { get; set; }
    public decimal? TotalQuantity { get; set; }      
    public int CreatedBy { get; set; }               
    public List<SaleOrderDetailDto>? Details { get; set; }
}

public class SaleOrderUpdateDto
{
    public int? PartyCode { get; set; }
    public DateTime? OrderDate { get; set; }
    public DateTime ValidFromDate { get; set; }
    public DateTime ValidTillDate { get; set; }
    public string? PartyOrderNumber { get; set; }
    public string? Remarks { get; set; }
    public decimal? TotalQuantity { get; set; }
    public List<SaleOrderDetailDto>? Details { get; set; }
}
