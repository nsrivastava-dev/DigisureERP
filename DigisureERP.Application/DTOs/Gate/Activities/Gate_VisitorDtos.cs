using System;

namespace DigisureERP.Application.DTOs.Gate.Activities
{
    public class Gate_VisitorDto
    {
        public decimal VisitorNumber { get; set; }
        public DateTime VisitDate { get; set; }
        public string VisitorName { get; set; } = string.Empty;
        public string VisitedEmployee { get; set; } = string.Empty;
        public byte Purpose { get; set; }
        public string? Vehicle { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public string? UserCode { get; set; }
        public string? Belongings { get; set; }
        public int? CardNo { get; set; }
        public bool? Meet { get; set; }
        public bool? Cancel { get; set; }
        public string? DivertedEmployee { get; set; }
        public string? PhoneNo { get; set; }
        public byte[]? Photo { get; set; }
        public int? ExpectedHours { get; set; }
        public int? ExpectedMinutes { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string? ActualPurpose { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class Gate_CreateVisitorDto
    {
        public decimal VisitorNumber { get; set; }
        public DateTime VisitDate { get; set; }
        public string VisitorName { get; set; } = string.Empty;
        public string VisitedEmployee { get; set; } = string.Empty;
        public byte Purpose { get; set; }
        public string? Vehicle { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public string? UserCode { get; set; }
        public string? Belongings { get; set; }
        public int? CardNo { get; set; }
        public bool? Meet { get; set; }
        public bool? Cancel { get; set; }
        public string? DivertedEmployee { get; set; }
        public string? PhoneNo { get; set; }
        public byte[]? Photo { get; set; }
        public int? ExpectedHours { get; set; }
        public int? ExpectedMinutes { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string? ActualPurpose { get; set; }
        public int? DataPeriod { get; set; }
    }

    public class Gate_UpdateVisitorDto
    {
        public decimal VisitorNumber { get; set; }
        public DateTime VisitDate { get; set; }
        public string? VisitorName { get; set; }
        public string? VisitedEmployee { get; set; }
        public byte? Purpose { get; set; }
        public string? Vehicle { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Company { get; set; }
        public string? Address { get; set; }
        public string? UserCode { get; set; }
        public string? Belongings { get; set; }
        public int? CardNo { get; set; }
        public bool? Meet { get; set; }
        public bool? Cancel { get; set; }
        public string? DivertedEmployee { get; set; }
        public string? PhoneNo { get; set; }
        public byte[]? Photo { get; set; }
        public int? ExpectedHours { get; set; }
        public int? ExpectedMinutes { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string? ActualPurpose { get; set; }
        public int? DataPeriod { get; set; }
    }
}