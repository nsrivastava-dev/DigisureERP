//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Master;
public class ProductAccounts
{
        public byte PaType { get; set; }
        public byte PaSaleType { get; set; }
        public bool PaFree { get; set; }
        public string? PaAccount { get; set; }
        public string? PaDetailHead { get; set; }
        public short? PaCostCentre { get; set; }
        public string PaSeason { get; set; } = string.Empty;
}