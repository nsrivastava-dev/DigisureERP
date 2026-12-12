//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Material.Master;
public class DepartmentBudget
{
        public short? BDataperiod { get; set; }
        public string? BDepartment { get; set; }
        public int? BBudgetCode { get; set; }
        public decimal? BAmount { get; set; }
        public decimal? BExpLpr { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
}