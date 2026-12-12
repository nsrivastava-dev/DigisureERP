//==============================Domain@Entities===============================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.Domain.Entities.MATERIAL.Activity
{
    public class Enquiry
    {
        public int DataPeriod { get; set; }
        public int EnquiryNo { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string SupplierCode { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string EnquiryDate { get; set; } = string.Empty;
        public int IndentDataPeriod { get; set; }
        public int IndentNo { get; set; }
        public string Narration { get; set; } = string.Empty;
        public string EnquiryType { get; set; } = string.Empty;
    }
}
