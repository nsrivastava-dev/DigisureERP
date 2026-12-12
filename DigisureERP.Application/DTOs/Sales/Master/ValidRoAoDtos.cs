//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_ValidRoAoDto        
public class Sales_ValidRoAoDto
{
        public string RoNo { get; set; } = string.Empty;
        public bool RoOrAo { get; set; }
        public DateTime RoDtFr { get; set; }
        public DateTime RoDtTl { get; set; }
        public DateTime RoDate { get; set; }
        public decimal RoQty { get; set; }
}
#endregion

#region Sales_CreateValidRoAoDto
public class Sales_CreateValidRoAoDto
{
        public string RoNo { get; set; } = string.Empty;
        public bool RoOrAo { get; set; }
        public DateTime RoDtFr { get; set; }
        public DateTime RoDtTl { get; set; }
        public DateTime RoDate { get; set; }
        public decimal RoQty { get; set; }
}
#endregion

#region Sales_UpdateValidRoAoDto
public class Sales_UpdateValidRoAoDto
{
        public bool RoOrAo { get; set; }
        public DateTime RoDtFr { get; set; }
        public DateTime RoDtTl { get; set; }
        public DateTime RoDate { get; set; }
        public decimal RoQty { get; set; }
}
#endregion        