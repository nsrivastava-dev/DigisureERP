namespace DigisureERP.Application.DTOs.Material.Master;

#region PlantDto
// == Added By Nitesh on 24.06.2026
public class PlantDto
{
    public int PlantCode { get; set; }
    public string? PlantName { get; set; }
    public string? PlantECC { get; set; }
}
#endregion

#region CreatePlantDto
// == Added By Nitesh on 24.06.2026
public class CreatePlantDto
{
    public int PlantCode { get; set; }
    public string? PlantName { get; set; }
    public string? PlantECC { get; set; }
}
#endregion

#region UpdateAccountPlantDto
// == Added By Nitesh on 24.06.2026
public class UpdatePlantDto
{
    public int PlantCode { get; set; }
    public string? PlantName { get; set; }
    public string? PlantECC { get; set; }
}
#endregion