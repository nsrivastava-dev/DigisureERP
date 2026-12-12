//==============================Domain@Entities===============================
//== AUTHOR NAME : GAURAV  SHUKLA
//== CREATE DATE : 28 Sep 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Material.Master;

public class OrderType
{
    public string? OtCode { get; set; }
    public string? OtName { get; set; }
    public int? OtLNumber { get; set; }
    public string? OtPrefix { get; set; }
    public bool? OtType { get; set; }
}