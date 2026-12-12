//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Master;
public class ValidRoAo
{
        public string RoNo { get; set; } = string.Empty;
        public bool RoOrAo { get; set; }
        public DateTime RoDtFr { get; set; }
        public DateTime RoDtTl { get; set; }
        public DateTime RoDate { get; set; }
        public decimal RoQty { get; set; }
}