using System;

//==============================Domain@Entities===============================
//== AUTHOR NAME : Gaurav Shukla
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Activities;

public class SaleAdviceDetail
{
    public short DataPeriod { get; set; }
    public int SaleAdviceNumber { get; set; }
    public byte SerialNumber { get; set; }
    public byte ProductCode { get; set; }
    public byte ProductGradeCode { get; set; }
    public decimal Quantity { get; set; }
    public decimal? Rate { get; set; }
    public string? Season { get; set; }
}