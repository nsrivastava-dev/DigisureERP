namespace DigisureERP.Application.DTOs.MATERIAL.Activity;

public class QuotationListDto
{
    public short DataPeriod { get; set; }
    public string? SuppCode { get; set; }
    public string? SuppName { get; set; }
    public string? QuotNo { get; set; }
    public DateTime? QuotDate { get; set; }
    public int? EnqNo { get; set; }
    public int Nego { get; set; }
    public int? IndNo { get; set; }
    public int ItemCount { get; set; }
    public string NegoLabel => Nego == 0 ? "Original" : Nego == 999 ? "PPD" : $"Nego ({Nego})";
}

public class QuotationItemDto
{
    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public string? ItemUOM { get; set; }
    public decimal? Qty { get; set; }
    public decimal? ARate { get; set; }
    public decimal? Disc { get; set; }
    public decimal? Rate { get; set; }
    public decimal? Packing { get; set; }
    public decimal? Forwording { get; set; }
    public decimal? Insurance { get; set; }
    public decimal? Loading { get; set; }
    public decimal? Freight { get; set; }
    public decimal? UnLoading { get; set; }
    public decimal? Misc { get; set; }
    public decimal? LandingRate { get; set; }
    public decimal? Tot { get; set; }
    public int? DeliveryPeriod { get; set; }
    public string? TcDeliveryPeriod { get; set; }
    public int? ValidityPeriod { get; set; }
    public string? TcValidityPeriod { get; set; }
    public int? PaymentPeriod { get; set; }
    public string? TcPaymentPeriod { get; set; }
    public int? WarranteePeriod { get; set; }
    public string? TcWarranteePeriod { get; set; }
    public string? TcPriceBasis { get; set; }
    public string? Narr { get; set; }
    public decimal? GSTRate { get; set; }
}

public class QuotationDto
{
    public short DataPeriod { get; set; }
    public string? SuppCode { get; set; }
    public string? SuppName { get; set; }
    public string? QuotNo { get; set; }
    public DateTime? QuotDate { get; set; }
    public int? EnqNo { get; set; }
    public short? EnqDataPeriod { get; set; }
    public int Nego { get; set; }
    public int? IndNo { get; set; }
    public short? IndDataPeriod { get; set; }
    public string? AdditionalInf { get; set; }
    public List<QuotationItemDto> Items { get; set; } = new();
}

public class QuotationSaveDto
{
    public short DataPeriod { get; set; }
    public string? SuppCode { get; set; }
    public string? QuotNo { get; set; }
    public string? QuotDate { get; set; }
    public int? EnqNo { get; set; }
    public short? EnqDataPeriod { get; set; }
    public int Nego { get; set; }
    public int? IndNo { get; set; }
    public short? IndDataPeriod { get; set; }
    public string? AdditionalInf { get; set; }
    public List<QuotationItemDto> Items { get; set; } = new();
}

public class QuotationFilterDto
{
    public short? DataPeriod { get; set; }
    public string? SuppCode { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTill { get; set; }
    public int? IndNo { get; set; }
    public int? EnqNo { get; set; }
}
