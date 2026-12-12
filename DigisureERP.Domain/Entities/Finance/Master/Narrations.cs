//==============================Domain@Entities===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class Narrations
{
        public int NCode { get; set; }
        public string? NAcCode { get; set; }
        public string? NCDetail { get; set; }
        public short? NCCode { get; set; }
        public string? NText1 { get; set; }
        public string? NText2 { get; set; }
        public string? NText3 { get; set; }
        public bool? NDbCr { get; set; }
        public decimal? NOpBal { get; set; }
        public decimal? NOpQty { get; set; }
        public decimal? NEstimate { get; set; }
}