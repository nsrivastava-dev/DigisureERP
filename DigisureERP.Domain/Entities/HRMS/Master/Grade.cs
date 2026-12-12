//==============================Domain@Entities===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.Domain.Entities.HRMS.Master;
public class Grade
{
    public string GCode { get; set; } = string.Empty;
    public string GName { get; set; } = string.Empty;
    public decimal GInitial { get; set; }
    public decimal? G1incr { get; set; }
    public decimal? G1sal { get; set; }
    public decimal? G2incr { get; set; }
    public decimal? G2sal { get; set; }
    public decimal? G3incr { get; set; }
    public decimal? G3sal { get; set; }
}