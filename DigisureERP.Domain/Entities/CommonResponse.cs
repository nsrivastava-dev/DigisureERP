using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Domain.Entities
{
    public class CommonResponse
    {
        public string? Message { get; set; }
        public bool Success { get; set; }
        public string Code { get; set; }
    } 
    public class CommonResponseForEnquiry
    {
        public string? Message { get; set; }
        public bool Success { get; set; }
        public string Code { get; set; }
        public string? EnquiryNumbersJson { get; set; }
    }
    public class FinancialYearResponse
    {
        public int FinancialYearID { get; set; }
        public string FinancialYearName { get; set; } = string.Empty;
        public int? Finance { get; set; }
        public int? Sales { get; set; }
        public int? Material { get; set; }
        public int? HRMS { get; set; }
    }
}
