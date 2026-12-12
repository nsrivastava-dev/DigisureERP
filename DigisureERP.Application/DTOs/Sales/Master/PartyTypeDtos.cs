namespace DigisureERP.Application.DTOs.Sales.Master;

#region PartyTypeDto
// == Added By Akash on 26.06.2026
public class PartyTypeDto
{
    public string? PartyTypeCode { get; set; }
    public string? PartyTypeName { get; set; }
    public int? PartyTypeType { get; set; }
    public string? PartyTypeLedger { get; set; }
}
#endregion

#region CreatePartyTypeDto
// == Added By Akash on 26.06.2026
public class CreatePartyTypeDto
{
    public string? PartyTypeCode { get; set; }
    public string? PartyTypeName { get; set; }
    public int? PartyTypeType { get; set; }
    public string? PartyTypeLedger { get; set; }
}
#endregion

#region UpdateAccountPartyTypeDto
// == Added By Akash on 26.06.2026
public class UpdatePartyTypeDto
{
    public string? PartyTypeCode { get; set; }
    public string? PartyTypeName { get; set; }
    public int? PartyTypeType { get; set; }
    public string? PartyTypeLedger { get; set; }
}
#endregion