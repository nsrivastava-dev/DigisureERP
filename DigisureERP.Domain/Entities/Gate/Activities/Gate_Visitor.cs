using System;

namespace DigisureERP.Domain.Entities.Gate.Activities
{
    public class Gate_Visitor
    {
        public decimal VisitorNumber { get; set; }          // V_NUMBER

        public DateTime VisitDate { get; set; }             // V_DATE

        public string? VisitorName { get; set; }            // V_NAME

        public string? VisitedEmployee { get; set; }        // V_VISITED_EMP

        public byte Purpose { get; set; }                   // V_PURPOSE

        public string? Vehicle { get; set; }                // V_VEHICLE

        public DateTime? ReturnDate { get; set; }           // V_RETURN_DATE

        public string? Company { get; set; }                // V_COMPANY

        public string? Address { get; set; }                // V_ADDRESS

        public string? UserCode { get; set; }               // V_UCODE

        public string? Belongings { get; set; }             // V_BELONGINGS

        public int? CardNo { get; set; }                    // V_CARD_NO

        public bool? Meet { get; set; }                     // V_MEET

        public bool? Cancel { get; set; }                   // V_CANCEL

        public string? DivertedEmployee { get; set; }       // V_DIVERTED_EMP

        public string? PhoneNo { get; set; }                // V_PHONE_NO

        public byte[]? Photo { get; set; }                  // V_PHOTO

        public int? ExpectedHours { get; set; }             // V_EXPECTED_HRS

        public int? ExpectedMinutes { get; set; }           // V_EXPECTED_MIN

        public DateTime? ExpectedDate { get; set; }         // V_EXPECTED_DATE

        public string? ActualPurpose { get; set; }          // V_ACTUAL_PURPOSE

        public int? DataPeriod { get; set; }                // V_DATAPERIOD
    }
}