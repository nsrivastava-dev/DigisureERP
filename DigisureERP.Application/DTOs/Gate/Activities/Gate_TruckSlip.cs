using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace DigisureERP.Application.DTOs.Gate.Activities
{
    // =========================
    // Truck Slip DTO
    // =========================

    public class Gate_TruckSlipDto
    {
        public int SlipNumber { get; set; }
        public DateTime SlipDate { get; set; }
        public string? Vehicle { get; set; }
        public string? Driver { get; set; }
        public byte SaleCode { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? UserCode { get; set; }
        public string? DriverLicenseNo { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? TareWeight { get; set; }
        public DateTime? GrossDate { get; set; }
        public DateTime? TareDate { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class Gate_CreateTruckSlipDto
    {
        public int SlipNumber { get; set; }
        public DateTime SlipDate { get; set; }
        public string? Vehicle { get; set; }
        public string? Driver { get; set; }
        public byte SaleCode { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? UserCode { get; set; }
        public string? DriverLicenseNo { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? TareWeight { get; set; }
        public DateTime? GrossDate { get; set; }
        public DateTime? TareDate { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class Gate_UpdateTruckSlipDto
    {
        public int SlipNumber { get; set; }
        public DateTime SlipDate { get; set; }
        public string? Vehicle { get; set; }
        public string? Driver { get; set; }
        public byte? SaleCode { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? UserCode { get; set; }
        public string? DriverLicenseNo { get; set; }
        public decimal? GrossWeight { get; set; }
        public decimal? TareWeight { get; set; }
        public DateTime? GrossDate { get; set; }
        public DateTime? TareDate { get; set; }
        public int? DataPeriod { get; set; }
    }


    // =========================
    // Truck Slip Detail DTO
    // =========================

    public class Gate_TruckSlipDetailDto
    {
        public int SlipNumber { get; set; }
        public int SerialNumber { get; set; }
        public string? Supplier { get; set; }
        public string? Grade { get; set; }
        public decimal? Qty { get; set; }
        public string? GPNo { get; set; }
        public DateTime? GPDate { get; set; }
        public string? Remark { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class Gate_CreateTruckSlipDetailDto
    {
        public int SlipNumber { get; set; }
        public int SerialNumber { get; set; }
        public string? Supplier { get; set; }
        public string? Grade { get; set; }
        public decimal? Qty { get; set; }
        public string? GPNo { get; set; }
        public DateTime? GPDate { get; set; }
        public string? Remark { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class Gate_UpdateTruckSlipDetailDto
    {
        public string? Supplier { get; set; }
        public string? Grade { get; set; }
        public decimal? Qty { get; set; }
        public string? GPNo { get; set; }
        public DateTime? GPDate { get; set; }
        public string? Remark { get; set; }
        public int? DataPeriod { get; set; }
    }
}