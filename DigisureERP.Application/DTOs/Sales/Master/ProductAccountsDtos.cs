//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_ProductAccountsDto        
public class Sales_ProductAccountsDto
{
        public byte PaType { get; set; }
        public byte PaSaleType { get; set; }
        public bool PaFree { get; set; }
        public string? PaAccount { get; set; }
        public string? PaDetailHead { get; set; }
        public short? PaCostCentre { get; set; }
        public string PaSeason { get; set; } = string.Empty;
}
#endregion

#region Sales_CreateProductAccountsDto
public class Sales_CreateProductAccountsDto
{
        public byte PaType { get; set; }
        public byte PaSaleType { get; set; }
        public bool PaFree { get; set; }
        public string? PaAccount { get; set; }
        public string? PaDetailHead { get; set; }
        public short? PaCostCentre { get; set; }
        public string PaSeason { get; set; } = string.Empty;
}
#endregion

#region Sales_UpdateProductAccountsDto
public class Sales_UpdateProductAccountsDto
{
        public string? PaAccount { get; set; }
        public string? PaDetailHead { get; set; }
        public short? PaCostCentre { get; set; }
}
#endregion        