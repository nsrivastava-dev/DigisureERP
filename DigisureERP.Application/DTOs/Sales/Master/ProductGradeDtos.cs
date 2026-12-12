//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Application.DTOs.Sales.Master;

#region Sales_ProductGradeDto        
public class Sales_ProductGradeDto
{
        public byte PgCode { get; set; }
        public byte PgGrade { get; set; }
        public string? PgName { get; set; }
        public decimal? PgPacketSize { get; set; }
        public decimal? PgAdviceDiff { get; set; }
        public decimal? PgPenaltyDays { get; set; }
        public string? PgUom { get; set; }
}
#endregion

#region Sales_CreateProductGradeDto
public class Sales_CreateProductGradeDto
{
        public byte PgCode { get; set; }
        public byte PgGrade { get; set; }
        public string? PgName { get; set; }
        public decimal? PgPacketSize { get; set; }
        public decimal? PgAdviceDiff { get; set; }
        public decimal? PgPenaltyDays { get; set; }
        public string? PgUom { get; set; }
}
#endregion

#region Sales_UpdateProductGradeDto
public class Sales_UpdateProductGradeDto
{
        public string? PgName { get; set; }
        public decimal? PgPacketSize { get; set; }
        public decimal? PgAdviceDiff { get; set; }
        public decimal? PgPenaltyDays { get; set; }
        public string? PgUom { get; set; }
}
#endregion        