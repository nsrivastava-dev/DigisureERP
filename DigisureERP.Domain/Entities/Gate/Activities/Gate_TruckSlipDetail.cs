using System;


namespace DigisureERP.Domain.Entities.Gate.Activities;


public class Gate_TruckSlipDetail
{
    public int SlipNumber { get; set; }          // TK_SLIP_NO

    public int SerialNumber { get; set; }        // TK_SERIAL_NO

    public string? Supplier { get; set; }        // TK_SUPPLIER

    public string? Grade { get; set; }           // TK_GRADE

    public decimal? Qty { get; set; }            // TK_QTY

    public string? GPNo { get; set; }            // TK_GP_NO

    public DateTime? GPDate { get; set; }        // TK_GP_DATE

    public string? Remark { get; set; }          // TK_REMARK

    public int? DataPeriod { get; set; }         // TK_Dataperiod
}