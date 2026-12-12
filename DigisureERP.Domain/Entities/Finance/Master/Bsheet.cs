//==============================Domain@Entities===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class Bsheet
{
    public int BhCode { get; set; }
    public string BhName { get; set; } = string.Empty;
    public DateTime? BhSDate { get; set; }
    public DateTime? BhEDate { get; set; }
}