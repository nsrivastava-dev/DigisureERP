namespace DigisureERP.Domain.Entities.Material.Master;
// == Added By Nitesh on 06.07.2026
public class TransferType
{
    public string? TransferTypeCode { get; set; }
    public string? TransferTypeName { get; set; }
    public int? LastNoOfIn { get; set; }
    public int? LastNoOfOutTransfer { get; set; }
    public int? Flag { get; set; }
    public bool? Adjustment { get; set; }
    public bool? Stationery { get; set; }
}