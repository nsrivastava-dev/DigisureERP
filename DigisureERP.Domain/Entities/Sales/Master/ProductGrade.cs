//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Master;
public class ProductGrade
{
        public byte PgCode { get; set; }
        public byte PgGrade { get; set; }
        public string? PgName { get; set; }
        public decimal? PgPacketSize { get; set; }
        public decimal? PgAdviceDiff { get; set; }
        public decimal? PgPenaltyDays { get; set; }
        public string? PgUom { get; set; }
}