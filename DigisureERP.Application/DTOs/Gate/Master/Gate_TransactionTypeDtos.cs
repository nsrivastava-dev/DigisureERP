namespace DigisureERP.Application.DTOs.Gate.Master;

#region TransactionTypeDto
public class Gate_TransactionTypeDto
{
    public string TranTypeCode { get; set; } = string.Empty;
    public string TranTypeName { get; set; } = string.Empty;
    public int InNumber { get; set; }
    public int OutNumber { get; set; }
    public byte TranType { get; set; }
    public bool? CheckInNumber { get; set; }
    public bool? CheckOutNumber { get; set; }
    public int? DataPeriod { get; set; }
}
#endregion

#region CreateTransactionTypeDto
public class Gate_CreateTransactionTypeDto
{
    public string TranTypeCode { get; set; } = string.Empty;
    public string TranTypeName { get; set; } = string.Empty;
    public int InNumber { get; set; }
    public int OutNumber { get; set; }
    public byte TranType { get; set; }
    public bool? CheckInNumber { get; set; }
    public bool? CheckOutNumber { get; set; }
    public int? DataPeriod { get; set; }
}
#endregion

#region UpdateTransactionTypeDto
public class Gate_UpdateTransactionTypeDto
{
    public string? TranTypeCode { get; set; }
    public string? TranTypeName { get; set; }
    public int? InNumber { get; set; }
    public int? OutNumber { get; set; }
    public byte? TranType { get; set; }
    public bool? CheckInNumber { get; set; }
    public bool? CheckOutNumber { get; set; }
    public int? DataPeriod { get; set; }
}
#endregion