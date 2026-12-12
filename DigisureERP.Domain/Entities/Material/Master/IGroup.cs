//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Material.Master;
public class IGroup
{
        public string IgCode { get; set; } = string.Empty;
        public string IgName { get; set; } = string.Empty;
        public string? IgAchead { get; set; }
        public string? IgLongName { get; set; }
}