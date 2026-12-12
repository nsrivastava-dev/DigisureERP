using System.Text.Json.Serialization;
namespace DigisureERP.Application.DTOs.Finance.Activities;

public class CaneTransporterFetchRequestDto
{
    public string FromDate { get; set; } = "";   // dd-MMM-yyyy
    public string ToDate { get; set; } = "";
    public int Season { get; set; }
}

public class CaneTransporterLineDto
{
    [JsonPropertyName("sap_code")] public string SapCode { get; set; } = "";
    [JsonPropertyName("transporter_Name")] public string Name { get; set; } = "";
    [JsonPropertyName("tds_code_tpt")] public string TdsCode { get; set; } = "";
    [JsonPropertyName("tds_per_tpt")] public decimal TdsPer { get; set; }
    [JsonPropertyName("ret_code_tpt")] public string RetCode { get; set; } = "";
    [JsonPropertyName("ret_per_tpt")] public decimal RetPer { get; set; }
    [JsonPropertyName("amount")] public decimal Amount { get; set; }
    [JsonPropertyName("TDSamount")] public decimal TdsAmount { get; set; }
    [JsonPropertyName("Retamount")] public decimal RetAmount { get; set; }
}

public class CaneTransporterFetchResultDto
{
    public bool Success { get; set; }
    public bool Locked { get; set; }
    public string? RefNo { get; set; }
    public string? Message { get; set; }
    public int Count { get; set; }
    public List<CaneTransporterLineDto> Data { get; set; } = [];
    public decimal TotalAmount { get; set; }
    public decimal TotalTds { get; set; }
    public decimal TotalRet { get; set; }
}

public class CaneTransporterPostRequestDto
{
    public string FromDate { get; set; } = "";
    public string ToDate { get; set; } = "";
    public int Season { get; set; }
    public DateTime VoucherDate { get; set; }
    public string Narration { get; set; } = "";
    public List<CaneTransporterLineDto> Lines { get; set; } = [];
}