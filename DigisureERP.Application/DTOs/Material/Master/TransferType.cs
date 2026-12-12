namespace DigisureERP.Application.DTOs.Material.Master;

#region TransferTypeDto
// == Added By Nitesh on 06.07.2026
public class TransferTypeDto
{
    public string? TransferTypeCode { get; set; }
    public string? TransferTypeName { get; set; }
    public int? LastNoOfIn { get; set; }
    public int? LastNoOfOutTransfer { get; set; }
    public int? Flag { get; set; }
    public bool? Adjustment { get; set; }
    public bool? Stationery { get; set; }
}
#endregion

#region CreateTransferTypeDto
// == Added By Nitesh on 06.07.2026
public class CreateTransferTypeDto
{
    public string? TransferTypeCode { get; set; }
    public string? TransferTypeName { get; set; }
    public int? LastNoOfIn { get; set; }
    public int? LastNoOfOutTransfer { get; set; }
    public int? Flag { get; set; }
    public bool? Adjustment { get; set; }
    public bool? Stationery { get; set; }
}
#endregion

#region UpdateAccountTransferTypeDto
// == Added By Nitesh on 06.07.2026
public class UpdateTransferTypeDto
{
    public string? TransferTypeCode { get; set; }
    public string? TransferTypeName { get; set; }
    public int? LastNoOfIn { get; set; }
    public int? Flag { get; set; }
    public int? LastNoOfOutTransfer { get; set; }
    public bool? Adjustment { get; set; }
    public bool? Stationery { get; set; }
}
#endregion