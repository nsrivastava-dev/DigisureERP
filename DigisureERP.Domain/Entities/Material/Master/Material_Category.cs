//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Material.Master;
public class Material_Category
{
        public string CgCode { get; set; } = string.Empty;
        public string? CgName { get; set; }
        public string CgMgroup { get; set; } = string.Empty;
        public string? CgOldCode { get; set; }
        public string? CgAchead { get; set; }
        public string? CgDtlCode { get; set; }
        public short? CgCcCode { get; set; }
        //public string? CgVatCategory { get; set; }
        public string? CgConsumptionAcCode { get; set; }
}