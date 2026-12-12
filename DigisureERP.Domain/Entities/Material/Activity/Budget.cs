//==============================Domain@Entities===============================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.Domain.Entities.MATERIAL.Activity;
public class Budget
{
        public int BDataperiod { get; set; }
        public string BCcentre { get; set; } = string.Empty;
        public int BHead { get; set; }
        public int BSeason { get; set; }
        public decimal? BGrant { get; set; }
        public decimal? BAGrant { get; set; }
        public decimal? BOpExpInd { get; set; }
        public decimal? BOpExpPo { get; set; }
        public decimal? BOpExpGi { get; set; }
        public decimal? BOpExpIss { get; set; }
        public decimal? BExpInd { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
        public string? BApprover { get; set; }
        public string? BQGrant { get; set; }
        public string? BAQGrant { get; set; }
        public string? BOpExpQInd { get; set; }
        public string? BOpExpQPo { get; set; }
        public string? BOpExpQGi { get; set; }
        public string? BOpExpQIss { get; set; }
}