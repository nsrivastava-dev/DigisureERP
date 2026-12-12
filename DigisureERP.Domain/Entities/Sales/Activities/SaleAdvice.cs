using System;
using System.Collections.Generic;

//==============================Domain@Entities===============================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Activities;

public class SaleAdvice
{
    public int SaleAdviceNumber { get; set; }
    public int? DataPeriod { get; set; }
    public string? DataPeriodName { get; set; }
    public int? AgentCode { get; set; }
    public DateTime ValidFromDate { get; set; }
    public DateTime ValidTillDate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public decimal? TotalQuantity { get; set; }
    public int? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public string? CreatedOn { get; set; }

    public List<SaleAdviceDetail> Details { get; set; } = new();
}