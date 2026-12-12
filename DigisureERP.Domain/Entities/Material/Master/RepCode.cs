//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Material.Master;
public class RepCode
{
        public int RpCode { get; set; }
        public string RpName { get; set; } = string.Empty;
        public string? RpDesc { get; set; }
        public string? RpAdnl { get; set; }
}