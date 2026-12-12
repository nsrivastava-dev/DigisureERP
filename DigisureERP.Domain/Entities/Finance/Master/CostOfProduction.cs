namespace DigisureERP.Domain.Entities.Finance.Master;

// == Added By Jaya on 09.07.2026
public class CostOfProduction
{
    #region Properties

    public short CostOfProductionCode { get; set; }
    public string? CostOfProductionName { get; set; }
    public bool? CostOfProductionConsiderForCop { get; set; }

    #endregion
}
