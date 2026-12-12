//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Material.Master;
public class MGroup
{
        public string MgCode { get; set; } = string.Empty;
        public string MgName { get; set; } = string.Empty;
        public string MgIgroup { get; set; } = string.Empty;
        public string? MgOldCode { get; set; }
        public string? MgAchead { get; set; }
        public string? MgCDetail { get; set; }
        public short? MgCCode { get; set; }
        //public decimal? MgVatRate { get; set; }
}