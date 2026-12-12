namespace DigisureERP.Application.DTOs.Material.Master;

#region UomDto
// == Added By Nitesh on 27.06.2026
public class UomDto
{
    public string? UomCode { get; set; }
    public string? UomName { get; set; }
    public int? UomPres { get; set; }
    public string? UomOldCode { get; set; }
}
#endregion

#region CreateUomDto
// == Added By Nitesh on 27.06.2026
public class CreateUomDto
{
    public string? UomCode { get; set; }
    public string? UomName { get; set; }
    public int? UomPres { get; set; }
    public string? UomOldCode { get; set; }
}
#endregion

#region UpdateAccountUomDto
// == Added By Nitesh on 27.06.2026
public class UpdateUomDto
{
    public string? UomCode { get; set; }
    public string? UomName { get; set; }
    public int? UomPres { get; set; }
    public string? UomOldCode { get; set; }
}
#endregion