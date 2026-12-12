using System;

namespace DigisureERP.Domain.Entities.Gate.Activities
{
    public class Gate_TruckSlip
    {
        public int SlipNumber { get; set; }                 // TS_SLIP_NO

        public DateTime SlipDate { get; set; }              // TS_DATE

        public string? Vehicle { get; set; }                // TS_VEHICLE

        public string? Driver { get; set; }                 // TS_DRIVER

        public byte SaleCode { get; set; }                  // TS_SALE_CODE

        public DateTime? ReturnDate { get; set; }           // TS_RETURN_DATE

        public string? UserCode { get; set; }               // TS_UCODE

        public string? DriverLicenseNo { get; set; }        // TS_Driver_LicenseNo

        public decimal? GrossWeight { get; set; }           // TS_GROSS_WEIGHT

        public decimal? TareWeight { get; set; }            // TS_TARE_WEIGHT

        public DateTime? GrossDate { get; set; }            // TS_Gross_DATE

        public DateTime? TareDate { get; set; }             // TS_Tare_Date

        public int? DataPeriod { get; set; }                // TS_Dataperiod
    }
}