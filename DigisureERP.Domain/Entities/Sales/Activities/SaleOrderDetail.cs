using System;

//==============================Domain@Entities===============================
//== AUTHOR NAME : Gaurav Shukla
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Sales.Activities;

public class SaleOrderDetail
{
    public int SerialNumber { get; set; }
    public int ProductCode { get; set; }
    public int ProductGradeCode { get; set; }
    public decimal Quantity { get; set; }
    public decimal? Rate { get; set; }
    public string? Season { get; set; }
    public string? StandardRemark { get; set; }
}