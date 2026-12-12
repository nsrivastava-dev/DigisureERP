namespace DigisureERP.Application.DTOs.Gate.Master;

#region ItemDto
public class Gate_ItemDto
{
    public string ItemCode { get; set; } = string.Empty;
    public string? ItemName { get; set; }
    public string? UOM { get; set; }
    public decimal? Stock { get; set; }
    public decimal? StockValue { get; set; }
    public decimal? OpeningBalance { get; set; }
    public decimal? OpeningValue { get; set; }
    public decimal? AverageRate { get; set; }
    public string? Class { get; set; }
    public byte? ItemType { get; set; }
    public bool? Lock { get; set; }
    public bool? Weightment { get; set; }
    public string? Narration { get; set; }
}
#endregion

#region CreateItemDto
public class Gate_CreateItemDto
{
    public string ItemCode { get; set; } = string.Empty;
    public string? ItemName { get; set; }
    public string? UOM { get; set; }
    public decimal? Stock { get; set; }
    public decimal? StockValue { get; set; }
    public decimal? OpeningBalance { get; set; }
    public decimal? OpeningValue { get; set; }
    public decimal? AverageRate { get; set; }
    public string? Class { get; set; }
    public byte? ItemType { get; set; }
    public bool? Lock { get; set; }
    public bool? Weightment { get; set; }
    public string? Narration { get; set; }
}
#endregion

#region UpdateItemDto
public class Gate_UpdateItemDto
{
    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public string? UOM { get; set; }
    public decimal? Stock { get; set; }
    public decimal? StockValue { get; set; }
    public decimal? OpeningBalance { get; set; }
    public decimal? OpeningValue { get; set; }
    public decimal? AverageRate { get; set; }
    public string? Class { get; set; }
    public byte? ItemType { get; set; }
    public bool? Lock { get; set; }
    public bool? Weightment { get; set; }
    public string? Narration { get; set; }
}
#endregion