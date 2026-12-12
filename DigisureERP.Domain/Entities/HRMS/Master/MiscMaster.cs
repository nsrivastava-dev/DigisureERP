//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class MiscMaster
{
        public string MsCode { get; set; } = string.Empty;
        public string MsName { get; set; } = string.Empty;
        public byte MsType { get; set; }
        public decimal? MsFare { get; set; }
}