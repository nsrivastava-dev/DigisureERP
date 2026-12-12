//==============================Domain@Entities===============================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.Domain.Entities.MATERIAL.Activity;
public class SupItem
{
        public string SiSupp { get; set; } = string.Empty;
        public string SiItem { get; set; } = string.Empty;
        public decimal? SiRate { get; set; }
        public decimal? SiSpQty { get; set; }
        public decimal? SiRjQty { get; set; }
        public decimal? SiValue { get; set; }
        public string? SiCatg { get; set; }
        public short? SiQuality { get; set; }
        public short? SiComRt { get; set; }
        public short? SiComDl { get; set; }
        public bool SiBlist { get; set; }
        public short? SiDelay { get; set; }
        public short? SiType { get; set; }
        public decimal? SiPacketSize { get; set; }
        public decimal? SiContractRate { get; set; }
        public bool? SiPrefferedVendor { get; set; }
}