//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Location
{
    public int LCode { get; set; }
    public string LName { get; set; } = string.Empty;
    public int? LManpower { get; set; }
}