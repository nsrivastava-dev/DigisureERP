namespace DigisureERP.Application.DTOs.Material.Master;

#region Material Parameter
// == Added By Nitesh on 06.07.2026
public class ParameterDto
{
    public int? ParameterCode { get; set; }
    public string? ParameterName { get; set; }
    public int? ParameterType { get; set; }
}
#endregion

#region CreateParameterDto
// == Added By Nitesh on 06.07.2026
public class CreateParameterDto
{
    public int? ParameterCode { get; set; }
    public string? ParameterName { get; set; }
    public int? ParameterType { get; set; }
}
#endregion

#region UpdateParameterDto
// == Added By Nitesh on 06.07.2026
public class UpdateParameterDto
{
    public int? ParameterCode { get; set; }
    public string? ParameterName { get; set; }
    public int? ParameterType { get; set; }
}
#endregion