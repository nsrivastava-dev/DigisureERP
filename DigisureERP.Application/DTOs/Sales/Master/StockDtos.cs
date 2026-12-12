//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_StockDto        
public class Sales_StockDto
{
        public string StType { get; set; } = string.Empty;
        public byte StProduct { get; set; }
        public byte StGrade { get; set; }
        public string? StName { get; set; }
        public decimal? StOpQty { get; set; }
        public decimal? StCurQty { get; set; }
        public decimal? StBrix { get; set; }
        public decimal? StPol { get; set; }
        public string? StTankType { get; set; }
        public bool? StFree { get; set; }
        public bool? StPrevOrCurrYear { get; set; }
        public string? StPolicyNo { get; set; }
        public decimal? StInsuredAmount { get; set; }
        public string? StSeason { get; set; }
        public string? StGodown { get; set; }
        public decimal? StOpLevyQty { get; set; }
        public bool? StInside { get; set; }
        public bool? StRawSugar { get; set; }
        public decimal? StCapacity { get; set; }
        public decimal? StHeight { get; set; }
        public decimal? StDrierHouse { get; set; }
        public int? StLocation { get; set; }
}
#endregion

#region Sales_CreateStockDto
public class Sales_CreateStockDto
{
        public string StType { get; set; } = string.Empty;
        public byte StProduct { get; set; }
        public byte StGrade { get; set; }
        public string? StName { get; set; }
        public decimal? StOpQty { get; set; }
        public decimal? StCurQty { get; set; }
        public decimal? StBrix { get; set; }
        public decimal? StPol { get; set; }
        public string? StTankType { get; set; }
        public bool? StFree { get; set; }
        public bool? StPrevOrCurrYear { get; set; }
        public string? StPolicyNo { get; set; }
        public decimal? StInsuredAmount { get; set; }
        public string? StSeason { get; set; }
        public string? StGodown { get; set; }
        public decimal? StOpLevyQty { get; set; }
        public bool? StInside { get; set; }
        public bool? StRawSugar { get; set; }
        public decimal? StCapacity { get; set; }
        public decimal? StHeight { get; set; }
        public decimal? StDrierHouse { get; set; }
        public int? StLocation { get; set; }
}
#endregion

#region Sales_UpdateStockDto
public class Sales_UpdateStockDto
{
        public string? StName { get; set; }
        public decimal? StOpQty { get; set; }
        public decimal? StCurQty { get; set; }
        public decimal? StBrix { get; set; }
        public decimal? StPol { get; set; }
        public string? StTankType { get; set; }
        public bool? StFree { get; set; }
        public bool? StPrevOrCurrYear { get; set; }
        public string? StPolicyNo { get; set; }
        public decimal? StInsuredAmount { get; set; }
        public string? StSeason { get; set; }
        public string? StGodown { get; set; }
        public decimal? StOpLevyQty { get; set; }
        public bool? StInside { get; set; }
        public bool? StRawSugar { get; set; }
        public decimal? StCapacity { get; set; }
        public decimal? StHeight { get; set; }
        public decimal? StDrierHouse { get; set; }
        public int? StLocation { get; set; }
}
#endregion        