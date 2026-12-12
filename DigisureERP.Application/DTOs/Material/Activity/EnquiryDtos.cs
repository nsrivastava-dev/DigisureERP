using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.DTOs.MATERIAL.Activity
{
    #region Get Indents for Enquiry
    public class Material_GetIndentForEnquiry
    {
        public int IndentNo { get; set; }
        public string IndentDate { get; set; } = string.Empty;
        public string DataPeriod { get; set; } = string.Empty;
        public string IndentType { get; set; } = string.Empty;
        public string RequiredDate { get; set; } = string.Empty;
        public string CostCentre { get; set; } = string.Empty;
        public string Indentor { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string ImExpectedConsumptionMonth { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class Material_GetIndentDetailForEnquiry
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Uom { get; set; } = string.Empty;
        public decimal Quantity { get; set; } 
        public decimal Stock { get; set; }
        public decimal OrderQuantity { get; set; }
        public decimal Rate { get; set; } 
        public decimal Amount { get; set; }
        public string ExpenseName { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
    }
    #endregion

    #region Create Enquiry
    public class Material_CreateEnquiryDto
    {
        public int? IndentDataPeriod { get; set; }   
        public int? EnquiryDataPeriod { get; set; }   
        public int? IndentNo { get; set; }   
        public string? Suppliers { get; set; }   

    }
    #endregion

    #region Get All Enquiries
    public class Material_GetAllEnquiryDto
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
    #endregion

    public class Material_EnquiredSupplier
    {
        public string SupplierCode { get; set; }
    }
}
